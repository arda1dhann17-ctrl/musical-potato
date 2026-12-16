using System.Collections.Generic;
using UnityEngine;

/// <summary>Bilinen parçaları (pencere, kapı, fener...) Blender modelleriyle değiştiren kısım.</summary>
public static partial class ModelSkinner
{
    class PartModel { public Mesh mesh; public string[] mats; public Matrix4x4 local; }
    static readonly Dictionary<string, PartModel> partCache = new Dictionary<string, PartModel>();

    static PartModel Get(string rel)
    {
        if (partCache.TryGetValue(rel, out var p)) return p;
        var prefab = ModelLibrary.Load(rel);
        var mf = prefab != null ? prefab.GetComponentInChildren<MeshFilter>() : null;
        if (mf != null)
        {
            var ms = mf.GetComponent<Renderer>().sharedMaterials;
            p = new PartModel { mesh = mf.sharedMesh, mats = new string[ms.Length], local = prefab.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix };
            for (int i = 0; i < ms.Length; i++) p.mats[i] = ms[i] != null ? ms[i].name : "";
        }
        partCache[rel] = p;
        return p;
    }

    static bool Has(string rel) => Get(rel) != null;

    /// <summary>Modeli parent'ın altına koyar. glass verilirse modeldeki "Cam"ın, altMat verilirse altKey'in yerine o malzeme geçer.</summary>
    static bool Put(Transform parent, string rel, Vector3 pos, Vector3 euler = default, Vector3? scale = null, Material glass = null,
                    string altKey = null, Material altMat = null)
    {
        var p = Get(rel);
        if (p == null) return false;
        var go = new GameObject("Model " + rel.Substring(rel.LastIndexOf('/') + 1));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = scale ?? Vector3.one;
        var target = go.transform;
        if (!p.local.isIdentity)
        {
            // FBX'in içinde dönüş kalmışsa bir alt nesne taşır
            target = new GameObject("Model").transform;
            target.SetParent(go.transform, false);
            target.localPosition = p.local.GetColumn(3);
            target.localRotation = p.local.rotation;
            target.localScale = p.local.lossyScale;
        }
        target.gameObject.AddComponent<MeshFilter>().sharedMesh = p.mesh;
        var r = target.gameObject.AddComponent<MeshRenderer>();
        var mats = new Material[p.mats.Length];
        for (int i = 0; i < mats.Length; i++)
        {
            string key = p.mats[i].StartsWith("K_") ? p.mats[i].Substring(2) : p.mats[i];
            mats[i] = glass != null && key == "Cam" ? glass : altKey != null && key == altKey ? altMat : M.ByModelName(key);
        }
        r.sharedMaterials = mats;
        ready.Add(r);
        return true;
    }

    static Material Mat(Transform t)
    {
        var r = t != null ? t.GetComponent<Renderer>() : null;
        return r != null ? r.sharedMaterial : null;
    }

    static bool IsMesh(Transform t, string mesh)
    {
        var f = t != null ? t.GetComponent<MeshFilter>() : null;
        return f != null && f.sharedMesh != null && f.sharedMesh.name.StartsWith(mesh);
    }

    /// <summary>Sadece görüntüyü kaldırır (çarpışma kutusu varsa kalır).</summary>
    static void Hide(Transform t)
    {
        var f = t != null ? t.GetComponent<MeshFilter>() : null;
        if (f != null) Strip(f);
    }

    static void HideAll(Transform root)
    {
        foreach (var f in root.GetComponentsInChildren<MeshFilter>(true))
            if (f != null && !ready.Contains(f.GetComponent<Renderer>())) Strip(f);
    }

    /// <summary>Grubun bütün görüntüsünü tek bir modelle değiştirir.</summary>
    static void Replace(Transform t, string rel, Vector3 pos = default, Vector3 euler = default, float scale = 1f)
    {
        if (!Has(rel)) return;
        HideAll(t);
        Put(t, rel, pos, euler, Vector3.one * scale);
    }

    static List<Transform> Kids(Transform t)
    {
        var l = new List<Transform>();
        foreach (Transform c in t) l.Add(c);
        return l;
    }

    /// <summary>Yere göre sabit "rastgele" sayı: sahne her kurulduğunda aynı sonucu verir.</summary>
    static float Hash(Transform t, int salt = 0)
    {
        var p = t.position;
        return (float)new System.Random(Mathf.RoundToInt(p.x * 53f) * 73856093 ^ Mathf.RoundToInt(p.z * 53f) * 19349663 ^ salt * 7919).NextDouble();
    }

    static void SwapParts(Transform root)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t == null) continue;
            switch (t.name)
            {
                case "Pencere": SwapWindow(t); break;
                case "Kanat": SwapDoorLeaf(t); break;
                case "Kapı Kasası": SwapFixedDoor(t); break;
                case "Baca": SwapChimney(t); break;
                case "Mahya": if (t.parent.Find("Çatı") != null) Hide(t); break; // yeni çatının kendi mahyası var
                case "Asılı Fener":
                    bool lit = false;
                    foreach (Transform c in t) if (Mat(c) == M.lanternLit) lit = true;
                    Replace(t, lit ? "Evler/Fener" : "Evler/FenerSonuk");
                    break;
                case "Çuval": Replace(t, "Evler/Cuval", default, default, Mathf.Lerp(0.9f, 1.12f, Hash(t))); break;
                case "Yatak": Replace(t, "Evler/Yatak"); break;
                case "Sandalye": Replace(t, "Evler/Sandalye"); break;
                case "Temel": OpenDoorways(t.parent); break;
                default: SwapOther(t); break;
            }
        }
    }

    static partial void SwapOther(Transform t);

    static void SwapWindow(Transform g)
    {
        var k = Kids(g);
        if (k.Count < 5 || Mat(k[1]) == null) return;
        var glass = Mat(k[1]);
        bool Tilted(Transform c) => Mathf.Abs(Mathf.DeltaAngle(0, c.localEulerAngles.z)) > 5f;
        bool damaged = false;
        for (int i = 5; i < k.Count; i++) if (Tilted(k[i])) damaged = true; // sarkmış kepenk ya da çakılı tahta
        bool broken = damaged && glass == M.glass && Hash(g) < 0.7f;
        if (!Put(g, broken ? "Evler/PencereKirik" : "Evler/Pencere", Vector3.zero, default, null, glass)) return;
        for (int i = 0; i < 5; i++) Hide(k[i]);
        for (int i = 5; i < k.Count; i++)
        {
            var c = k[i];
            if (c.name == "Kepenk")
            {
                float side = Mathf.Sign(c.localPosition.x), z = c.localEulerAngles.z;
                bool put = Put(g, Tilted(c) || (damaged && Hash(c, 3) < 0.4f) ? "Evler/KepenkKirik" : "Evler/Kepenk",
                    c.localPosition + new Vector3(side * 0.02f, 0, -0.02f), new Vector3(0, side * Hash(c, 5) * -9f, z), new Vector3(side, 1, 1));
                if (!put) continue; // model yoksa eski kepenk kalır
                Hide(c);
                if (i + 1 < k.Count) Hide(k[++i]);
            }
            else if (Mat(c) == M.wood && Tilted(c))
                c.localPosition += new Vector3(0, 0, 0.05f); // çakılı tahta: yeni pervaz biraz daha kalın
            else if (Mat(c) == M.wood && Has("Evler/CicekKutusu"))
            {
                Put(g, "Evler/CicekKutusu", new Vector3(0, -0.75f, 0.27f));
                Hide(c);
            }
            else if (Mat(c) == M.leaves && Has("Evler/CicekKutusu")) Hide(c);
        }
    }

    static void SwapDoorLeaf(Transform pivot)
    {
        var k = Kids(pivot);
        if (k.Count < 8 || k[0].name != "Kanat Gövdesi") return;
        if (!Put(pivot, "Evler/KapiKanat", Vector3.zero)) return;
        for (int i = 0; i < 8; i++) Hide(k[i]);
        for (int i = 8; i < k.Count; i++) k[i].localPosition += new Vector3(0, 0, 0.02f); // kilit ve sürgü
    }

    /// <summary>Girilemeyen evin kapısı: kasadan sonra gelen 4 tahta, 2 demir, 1 tokmak.</summary>
    static void SwapFixedDoor(Transform frame)
    {
        var parent = frame.parent;
        int at = frame.GetSiblingIndex();
        if (parent.childCount < at + 8) return;
        var k = Kids(parent).GetRange(at + 1, 7);
        if (!IsMesh(k[6], "Sphere")) return;
        var p = frame.localPosition;
        if (!Put(parent, "Evler/KapiKanat", new Vector3(-0.525f, p.y - 1.03f, p.z + 0.04f), default, new Vector3(0.875f, 0.92f, 1f))) return;
        foreach (var c in k) Hide(c);
    }

    /// <summary>Cephe kuşakları kapının önünden geçmesin: kapı boyunca kesilir.</summary>
    static void OpenDoorways(Transform house)
    {
        var doors = new List<Vector3>(); // x, z, (1: ön/arka duvar, 0: yan duvar)
        foreach (Transform c in house)
            if (c.name == "Kapı Kasası") doors.Add(new Vector3(c.localPosition.x, 1, c.localPosition.z));
            else if (c.GetComponent<Door>() != null) doors.Add(new Vector3(c.localPosition.x, Mathf.Abs(Mathf.Sin(c.localEulerAngles.y * Mathf.Deg2Rad)) < 0.5f ? 1 : 0, c.localPosition.z));
        foreach (var b in Kids(house))
        {
            if (Mat(b) != M.timber || Mathf.Abs(b.localScale.y - 0.16f) > 0.001f || b.localPosition.y > 2.6f) continue;
            bool alongX = b.localScale.x > 3f && b.localScale.z < 0.2f, alongZ = b.localScale.z > 3f && b.localScale.x < 0.2f;
            if (!alongX && !alongZ) continue;
            foreach (var d in doors)
            {
                var p = b.localPosition;
                if (alongX != (d.y > 0.5f) || Mathf.Abs(alongX ? p.z - d.z : p.x - d.x) > 0.35f) continue;
                float len = alongX ? b.localScale.x : b.localScale.z, mid = alongX ? p.x : p.z, at = alongX ? d.x : d.z;
                float a0 = mid - len / 2, a1 = at - 0.68f, b0 = at + 0.68f, b1 = mid + len / 2;
                if (a1 - a0 < 0.2f || b1 - b0 < 0.2f) break;
                var copy = Object.Instantiate(b.gameObject, house).transform;
                void Set(Transform t, float s, float e)
                {
                    var q = p; var sc = b.localScale;
                    if (alongX) { q.x = (s + e) / 2; sc.x = e - s; } else { q.z = (s + e) / 2; sc.z = e - s; }
                    t.localPosition = q; t.localScale = sc;
                }
                Set(copy, a0, a1);
                Set(b, b0, b1);
                break;
            }
        }
    }

    static void SwapChimney(Transform t)
    {
        if (!Has("Evler/Baca")) return;
        var parent = t.parent;
        int at = t.GetSiblingIndex();
        var cap = at + 1 < parent.childCount ? parent.GetChild(at + 1) : null;
        Put(parent, "Evler/Baca", t.localPosition + new Vector3(0, t.localScale.y / 2 + 0.08f, 0), new Vector3(0, Hash(t) < 0.5f ? 0 : 180, 0));
        if (Mat(cap) == M.darkStone) Hide(cap);
        Hide(t);
    }
}
