using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Basit şekillerden kurulan köyü Blender modelleri ve dokularla giydirir.
/// 1) Pencere, kapı, fener, baca, çuval gibi bilinen parçaları FBX modelleriyle değiştirir.
/// 2) Kalan kutu ve silindirleri pahlı, dokusu doğru ölçekte ağlara çevirip yapı yapı birleştirir.
/// Çarpışma kutularına, bileşenlere (Door, Container...) ve yerlere dokunmaz.
/// Modeller klasörde yoksa hiçbir şey yapmaz: eski görünüş kalır.
/// </summary>
public static partial class ModelSkinner
{
    const string AssetPath = MeshGen.Folder + "/KoyAglari.asset";
    const float CellSize = 14f;
    public const string MeshName = "Birleşik Ağ";

    static BuildMats M;
    static readonly HashSet<Renderer> ready = new HashSet<Renderer>();   // dokusu hazır (FBX) parçalar
    static readonly HashSet<Object> referenced = new HashSet<Object>();  // oyun kodunun tuttuğu nesneler
    static KoyAglari store;
    static int meshCount, triCount;

    public static bool Available => ModelLibrary.Load("Evler/Pencere") != null && ModelLibrary.Tex("Evler/Doku_Siva") != null;

    /// <summary>roots: parçaları değişip yapı yapı birleştirilir. swapOnly (orman, yaratıklar): sadece parçaları değişir.</summary>
    public static void Apply(BuildMats mats, Transform[] roots, params Transform[] swapOnly)
    {
        M = mats;
        ready.Clear();
        partCache.Clear();
        meshCount = triCount = 0;
        CollectReferences();
        foreach (var r in roots) if (r != null) SwapParts(r);
        foreach (var r in swapOnly) if (r != null) SwapParts(r);
        SoftenGlints();
        if (!Available) return; // ev dokuları yoksa yapılar birleştirilmez, eski hâliyle kalır
        store = AssetDatabase.LoadAssetAtPath<KoyAglari>(AssetPath);
        if (store == null)
        {
            store = ScriptableObject.CreateInstance<KoyAglari>();
            AssetDatabase.CreateAsset(store, AssetPath);
        }
        else
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetPath))
                if (o is Mesh) Object.DestroyImmediate(o, true);
        foreach (var r in roots) if (r != null) Bake(r);
        EditorUtility.SetDirty(store);
        Debug.Log($"korkuOyn: köy giydirildi ({meshCount} ağ, {triCount} üçgen).");
    }

    /// <summary>
    /// Sandık, dolap ve çekmecelerdeki küçük parıltılar bütün evi bir kez daha çizdiriyordu.
    /// Köşe ışığı olunca aynı parıltı bedavaya gelir, asıl lambalara da yer açılır.
    /// </summary>
    static void SoftenGlints()
    {
        foreach (var c in Object.FindObjectsByType<Container>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.glint != null) c.glint.renderMode = LightRenderMode.ForceVertex;
    }

    // ================= OYUN KODUNUN TUTTUĞU NESNELER =================

    static void CollectReferences()
    {
        referenced.Clear();
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (mb == null) continue;
            var p = new SerializedObject(mb).GetIterator();
            while (p.Next(true))
            {
                if (p.propertyType != SerializedPropertyType.ObjectReference || p.objectReferenceValue == null) continue;
                if (p.propertyPath == "m_GameObject" || p.propertyPath == "m_Script") continue;
                var o = p.objectReferenceValue;
                if (o is GameObject g) referenced.Add(g);
                else if (o is Renderer rr) { referenced.Add(rr); referenced.Add(rr.gameObject); }
                else if (o is Component c) referenced.Add(c.gameObject);
            }
        }
    }

    /// <summary>Bu nesne kendi başına hareket edebilir ya da gizlenebilir: ağı kendi içinde kalmalı.</summary>
    static bool IsOwner(Transform t) =>
        !t.gameObject.activeSelf || referenced.Contains(t.gameObject) || t.GetComponent<MonoBehaviour>() != null;

    static bool Skip(Renderer r) =>
        r.name.StartsWith("Yazı") || referenced.Contains(r) || r.GetComponent<TallGrass>() != null || r.name == MeshName;

    // ================= BİRLEŞTİRME =================

    static void Bake(Transform root)
    {
        var byOwner = new Dictionary<Transform, List<MeshFilter>>();
        void Walk(Transform t, Transform owner)
        {
            if (t.GetComponent<Npc>() != null || t.name == NatureName) return; // köylüler ve ağaçlar ayrı
            if (IsOwner(t) || t.parent == root) owner = t;
            var mf = t.GetComponent<MeshFilter>();
            var r = t.GetComponent<MeshRenderer>();
            if (mf != null && r != null && mf.sharedMesh != null && !Skip(r))
            {
                if (!byOwner.TryGetValue(owner, out var list)) byOwner[owner] = list = new List<MeshFilter>();
                list.Add(mf);
            }
            foreach (Transform c in t) Walk(c, owner);
        }
        Walk(root, root);

        foreach (var kv in byOwner)
        {
            // Geniş alanlar (mezarlık, tarla, çit) hücrelere bölünür ki görünmeyen yerler çizilmesin
            var b = new Bounds(kv.Value[0].transform.position, Vector3.zero);
            foreach (var f in kv.Value) b.Encapsulate(f.transform.position);
            bool split = Mathf.Max(b.size.x, b.size.z) > CellSize * 1.4f;
            var cells = new Dictionary<Vector2Int, List<MeshFilter>>();
            foreach (var f in kv.Value)
            {
                var p = f.transform.position;
                var key = split ? new Vector2Int(Mathf.FloorToInt(p.x / CellSize), Mathf.FloorToInt(p.z / CellSize)) : Vector2Int.zero;
                if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<MeshFilter>();
                list.Add(f);
            }
            foreach (var c in cells.Values) BakeChunk(kv.Key, c);
        }
    }

    static void BakeChunk(Transform owner, List<MeshFilter> parts)
    {
        var e = new Emitter(owner, M);
        foreach (var f in parts) e.Emit(f, ready.Contains(f.GetComponent<Renderer>()));
        var mesh = e.Build(out var mats);
        if (mesh == null) return;
        mesh.name = "Ag_" + (++meshCount) + "_" + owner.name;
        for (int i = 0; i < mesh.subMeshCount; i++) triCount += (int)(mesh.GetIndexCount(i) / 3);
        MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Medium);
        AssetDatabase.AddObjectToAsset(mesh, store);
        // Ekran kartına yüklendikten sonra bellekteki kopya silinsin (tarayıcıda yer açar)
        var so = new SerializedObject(mesh);
        so.FindProperty("m_IsReadable").boolValue = false;
        so.ApplyModifiedPropertiesWithoutUndo();

        var go = new GameObject(MeshName);
        go.transform.SetParent(owner, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterials = mats;

        foreach (var f in parts) Strip(f);
    }

    /// <summary>Eski görüntüyü kaldırır; çarpışma kutusu ya da başka işi olan nesne yerinde kalır.</summary>
    static void Strip(MeshFilter f)
    {
        var go = f.gameObject;
        Object.DestroyImmediate(go.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(f);
        if (go.GetComponents<Component>().Length == 1 && go.transform.childCount == 0 && !referenced.Contains(go))
            Object.DestroyImmediate(go);
    }
}
