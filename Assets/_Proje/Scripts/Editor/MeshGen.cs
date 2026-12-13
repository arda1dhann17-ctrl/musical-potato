using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Çatı, koni, piramit ve kaya gibi Unity'de hazır olmayan şekilleri üretir ve kaydeder.</summary>
public static class MeshGen
{
    public const string Folder = "Assets/_Proje/Generated";

    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

    public static void ClearCache() => cache.Clear();

    static Mesh SaveMesh(string name, Mesh mesh)
    {
        string path = $"{Folder}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            mesh = existing;
        }
        else
        {
            AssetDatabase.CreateAsset(mesh, path);
        }
        cache[name] = mesh;
        return mesh;
    }

    /// <summary>Üçgen prizma (beşik çatı). 1x1x1 birim: taban y=0, sırt y=1, sırt z ekseni boyunca.</summary>
    public static Mesh Prism()
    {
        if (cache.TryGetValue("Prizma", out var m) && m != null) return m;
        var v = new List<Vector3>();
        var t = new List<int>();
        Vector3 a = new Vector3(-0.5f, 0, -0.5f), b = new Vector3(0.5f, 0, -0.5f), c = new Vector3(0, 1, -0.5f);
        Vector3 a2 = new Vector3(-0.5f, 0, 0.5f), b2 = new Vector3(0.5f, 0, 0.5f), c2 = new Vector3(0, 1, 0.5f);
        void Quad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { int i = v.Count; v.Add(p0); v.Add(p1); v.Add(p2); v.Add(p3); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        void Tri(Vector3 p0, Vector3 p1, Vector3 p2) { int i = v.Count; v.Add(p0); v.Add(p1); v.Add(p2); t.AddRange(new[] { i, i + 1, i + 2 }); }
        Tri(a, c, b);          // ön üçgen
        Tri(b2, c2, a2);       // arka üçgen
        Quad(a, a2, c2, c);    // sol eğim
        Quad(b, c, c2, b2);    // sağ eğim
        Quad(a, b, b2, a2);    // taban
        return SaveMesh("Prizma", Build(v, t, true));
    }

    /// <summary>Koni (çam ağacı katmanı). Taban yarıçapı 0.5, yükseklik 1.</summary>
    public static Mesh Cone(int sides = 10)
    {
        string key = "Koni" + sides;
        if (cache.TryGetValue(key, out var m) && m != null) return m;
        var v = new List<Vector3>();
        var t = new List<int>();
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
            var p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0, Mathf.Sin(a0) * 0.5f);
            var p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0, Mathf.Sin(a1) * 0.5f);
            int k = v.Count;
            v.Add(p0); v.Add(new Vector3(0, 1, 0)); v.Add(p1);
            t.AddRange(new[] { k, k + 1, k + 2 });
            k = v.Count;
            v.Add(p0); v.Add(p1); v.Add(Vector3.zero);
            t.AddRange(new[] { k, k + 1, k + 2 });
        }
        return SaveMesh(key, Build(v, t, true));
    }

    /// <summary>Kare tabanlı piramit (kule çatısı). 1x1 taban, yükseklik 1.</summary>
    public static Mesh Pyramid()
    {
        if (cache.TryGetValue("Piramit", out var m) && m != null) return m;
        var v = new List<Vector3>();
        var t = new List<int>();
        Vector3 top = new Vector3(0, 1, 0);
        Vector3[] c = { new Vector3(-0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f), new Vector3(0.5f, 0, -0.5f) };
        for (int i = 0; i < 4; i++)
        {
            int k = v.Count;
            v.Add(c[i]); v.Add(top); v.Add(c[(i + 1) % 4]);
            t.AddRange(new[] { k, k + 2, k + 1 });
        }
        return SaveMesh("Piramit", Build(v, t, true));
    }

    /// <summary>Pürüzlü kaya. Farklı tohumlarla farklı kayalar çıkar.</summary>
    public static Mesh Rock(int seed)
    {
        string key = "Kaya" + seed;
        if (cache.TryGetValue(key, out var m) && m != null) return m;
        var src = Resources.GetBuiltinResource<Mesh>("New-Sphere.fbx");
        var v = new List<Vector3>(src.vertices);
        var rnd = new System.Random(seed);
        var offsets = new Dictionary<Vector3, float>();
        for (int i = 0; i < v.Count; i++)
        {
            var key2 = new Vector3(Mathf.Round(v[i].x * 1000), Mathf.Round(v[i].y * 1000), Mathf.Round(v[i].z * 1000));
            if (!offsets.TryGetValue(key2, out float o))
            {
                o = 0.75f + (float)rnd.NextDouble() * 0.45f;
                offsets[key2] = o;
            }
            var p = v[i] * o;
            p.y *= 0.65f;
            v[i] = p;
        }
        var mesh = new Mesh { name = key };
        mesh.SetVertices(v);
        mesh.SetTriangles(src.triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return SaveMesh(key, mesh);
    }

    static Mesh Build(List<Vector3> v, List<int> t, bool flat)
    {
        var mesh = new Mesh();
        mesh.SetVertices(v);
        mesh.SetTriangles(t, 0);
        var uv = new List<Vector2>();
        foreach (var p in v) uv.Add(new Vector2(p.x + p.z, p.y));
        mesh.SetUVs(0, uv);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>Kaydedilmiş bir şekli sahneye ekler.</summary>
    /// <summary>
    /// Uzun çimen öbeği: çift yüzlü ince yapraklar. Her yaprak zemine oturur (ground: dünya x,z -> y).
    /// </summary>
    public static Mesh GrassPatch(string name, Vector3 center, float radius, int seed, System.Func<float, float, float> ground)
    {
        var rnd = new System.Random(seed);
        float R() => (float)rnd.NextDouble();
        int blades = Mathf.RoundToInt(radius * radius * 42f);
        var verts = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < blades; i++)
        {
            float a = R() * Mathf.PI * 2f;
            float r = Mathf.Sqrt(R()) * radius;
            var basePos = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            basePos.y = ground(center.x + basePos.x, center.z + basePos.z) - center.y - 0.05f;
            float edge = 1f - Mathf.Clamp01((r / radius - 0.7f) / 0.3f) * 0.45f; // kenarda daha kısa
            float h = (0.95f + R() * 0.6f) * edge;
            float w = 0.06f + R() * 0.07f;
            float yaw = R() * Mathf.PI * 2f;
            var right = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw)) * (w * 0.5f);
            var lean = new Vector3(R() - 0.5f, 0f, R() - 0.5f) * (h * 0.7f);
            var tip = basePos + Vector3.up * h + lean;
            var mid = basePos + Vector3.up * (h * 0.5f) + lean * 0.3f;
            // Ön yüz
            int v = verts.Count;
            verts.Add(basePos - right); verts.Add(basePos + right);
            verts.Add(mid - right * 0.6f); verts.Add(mid + right * 0.6f); verts.Add(tip);
            tris.AddRange(new[] { v, v + 2, v + 1, v + 1, v + 2, v + 3, v + 2, v + 4, v + 3 });
            // Arka yüz
            v = verts.Count;
            verts.Add(basePos - right); verts.Add(basePos + right);
            verts.Add(mid - right * 0.6f); verts.Add(mid + right * 0.6f); verts.Add(tip);
            tris.AddRange(new[] { v, v + 1, v + 2, v + 1, v + 3, v + 2, v + 2, v + 3, v + 4 });
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return SaveMesh(name, mesh);
    }

    public static GameObject Place(Transform parent, Mesh mesh, Vector3 pos, Vector3 scale, Vector3 euler, Material mat, bool collider = false, string name = null)
    {
        var go = new GameObject(name ?? mesh.name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = scale;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        if (collider)
        {
            var mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
            mc.convex = true;
        }
        return go;
    }
}
