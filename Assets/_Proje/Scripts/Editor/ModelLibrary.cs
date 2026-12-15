using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Blender'da yapılan modeller (Assets/_Proje/Models). Model dosyası varsa onu kullanır;
/// yoksa hiçbir şey yapmaz ve eski basit şekiller görünür.
/// </summary>
public static class ModelLibrary
{
    public const string Root = "Assets/_Proje/Models/";

    /// <summary>FBX'i doğru ayarlarla yükler. Dosya yoksa null döner.</summary>
    public static GameObject Load(string relPath, bool skinned = false)
    {
        string path = Root + relPath + ".fbx";
        var imp = AssetImporter.GetAtPath(path) as ModelImporter;
        if (imp == null) return null;
        // "None" seçilirse Unity iskeleti atar; kemikli modeller Generic olmalı
        var rigType = skinned ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None;
        if (!imp.isReadable || imp.animationType != rigType || imp.importAnimation || imp.importCameras || imp.importLights)
        {
            imp.isReadable = true;
            imp.animationType = rigType;
            imp.importAnimation = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    public static Texture2D Tex(string relPath, bool normal = false)
    {
        string path = Root + relPath + ".png";
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return null;
        var want = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        if (imp.textureType != want || imp.maxTextureSize != 1024)
        {
            imp.textureType = want;
            imp.maxTextureSize = 1024;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    /// <summary>
    /// Canavarın basit şekillerini Blender modeliyle değiştirir. Hareketleri MonsterRig yapar:
    /// model aynı eklemlere bağlanır, davranış ve hız aynı kalır.
    /// </summary>
    public static bool ApplyMonster(Monster monster, BuildMats M)
    {
        var prefab = Load("Canavar/Canavar", true);
        if (prefab == null) return false;
        var inst = Object.Instantiate(prefab);
        try
        {
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var srcSmr = inst.GetComponentInChildren<SkinnedMeshRenderer>();
            if (srcSmr == null) { Debug.LogWarning("korkuOyn: canavar modelinde iskelet yok, eski görünüş kullanılıyor."); return false; }
            var rig = monster.rig;
            var map = Joints(rig);
            var srcBones = srcSmr.bones;
            var bones = new Transform[srcBones.Length];
            for (int i = 0; i < bones.Length; i++)
                if (!map.TryGetValue(srcBones[i].name, out bones[i]))
                {
                    Debug.LogWarning("korkuOyn: canavarda bilinmeyen eklem: " + srcBones[i].name);
                    return false;
                }

            // Model dik duruşta ve kolları 18 derece açık yapıldı: bağlarken eklemler geçici olarak o duruşa alınır
            Quaternion neckRot = rig.neck.localRotation, armL = rig.upperArmL.localRotation, armR = rig.upperArmR.localRotation;
            rig.neck.localRotation = Quaternion.identity;
            rig.upperArmL.localRotation = Quaternion.Euler(0f, 0f, -18f);
            rig.upperArmR.localRotation = Quaternion.Euler(0f, 0f, 18f);
            var root = rig.transform;
            for (int i = 0; i < bones.Length; i++)
                if (Vector3.Distance(root.InverseTransformPoint(bones[i].position), srcBones[i].position) > 0.02f)
                    Debug.LogWarning("korkuOyn: eklem yeri tutmuyor: " + srcBones[i].name + " " + root.InverseTransformPoint(bones[i].position) + " / " + srcBones[i].position);

            var src = srcSmr.sharedMesh;
            var toRoot = srcBones[0].localToWorldMatrix * src.bindposes[0];
            // Kayıtlı ağ varsa içi yeniden doldurulur (üstüne kopyalamak kemikli ağlarda köşeleri siliyor)
            const string meshPath = MeshGen.Folder + "/CanavarGovde.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh(); else mesh.Clear();
            mesh.name = "CanavarGovde";
            var v = src.vertices; var n = src.normals; var t = src.tangents;
            for (int i = 0; i < v.Length; i++) v[i] = toRoot.MultiplyPoint3x4(v[i]);
            for (int i = 0; i < n.Length; i++) n[i] = toRoot.MultiplyVector(n[i]).normalized;
            for (int i = 0; i < t.Length; i++) { Vector3 d = toRoot.MultiplyVector(t[i]).normalized; t[i] = new Vector4(d.x, d.y, d.z, t[i].w); }
            mesh.vertices = v; mesh.normals = n; mesh.tangents = t; mesh.uv = src.uv; mesh.boneWeights = src.boneWeights;
            mesh.subMeshCount = src.subMeshCount;
            for (int i = 0; i < src.subMeshCount; i++) mesh.SetTriangles(src.GetTriangles(i), i);
            var bind = new Matrix4x4[bones.Length];
            for (int i = 0; i < bones.Length; i++) bind[i] = bones[i].worldToLocalMatrix * root.localToWorldMatrix;
            mesh.bindposes = bind;
            mesh.RecalculateBounds();
            if (isNew) AssetDatabase.CreateAsset(mesh, meshPath); else EditorUtility.SetDirty(mesh);
            rig.neck.localRotation = neckRot;
            rig.upperArmL.localRotation = armL;
            rig.upperArmR.localRotation = armR;

            foreach (var r in monster.GetComponentsInChildren<MeshRenderer>(true)) Object.DestroyImmediate(r.gameObject);
            var go = new GameObject("Model");
            go.transform.SetParent(root, false);
            var smr = go.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = mesh;
            smr.quality = SkinQuality.Bone4; // tarayıcıda da eklemler düzgün bükülsün
            smr.bones = bones;
            smr.rootBone = rig.body;
            smr.localBounds = new Bounds(new Vector3(0f, 1.4f, 0f), new Vector3(3.6f, 3.6f, 3.6f)); // kollar açılınca da görünsün
            var mats = new Material[srcSmr.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                string m = srcSmr.sharedMaterials[i] != null ? srcSmr.sharedMaterials[i].name : "";
                mats[i] = m.Contains("Dis") ? M.monsterTeeth : m.Contains("Goz") ? M.monsterEye : m.Contains("Pacavra") ? M.monsterCloth : M.MonsterModel();
            }
            smr.sharedMaterials = mats;
            return true;
        }
        finally { Object.DestroyImmediate(inst); }
    }

    static Dictionary<string, Transform> Joints(MonsterRig r)
    {
        var d = new Dictionary<string, Transform>
        {
            ["body"] = r.body, ["torso"] = r.torso, ["neck"] = r.neck, ["head"] = r.head, ["jaw"] = r.jaw,
            ["upperL"] = r.upperArmL, ["upperR"] = r.upperArmR, ["foreL"] = r.foreArmL, ["foreR"] = r.foreArmR,
            ["thighL"] = r.thighL, ["thighR"] = r.thighR, ["shinL"] = r.shinL, ["shinR"] = r.shinR,
        };
        for (int i = 0; i < r.fingersL.Length; i++) d["fingerL" + i] = r.fingersL[i];
        for (int i = 0; i < r.fingersR.Length; i++) d["fingerR" + i] = r.fingersR[i];
        for (int i = 0; i < r.cloth.Length; i++) d["cloth" + i] = r.cloth[i];
        return d;
    }
}
