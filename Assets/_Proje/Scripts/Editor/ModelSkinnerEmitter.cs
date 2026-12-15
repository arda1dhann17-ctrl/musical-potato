using System.Collections.Generic;
using UnityEngine;

/// <summary>Şekilleri ölçülü dokulu ağlara çeviren kısım.</summary>
public static partial class ModelSkinner
{
    class Emitter
    {
        readonly Matrix4x4 toOwner;
        readonly BuildMats M;
        readonly List<Vector3> V = new List<Vector3>(), N = new List<Vector3>();
        readonly List<Vector2> U = new List<Vector2>();
        readonly Dictionary<Material, List<int>> T = new Dictionary<Material, List<int>>();
        System.Random rnd;
        Matrix4x4 xf;      // parçanın ölçüsüz (metre) yerelinden sahibine
        Material mat;

        public Emitter(Transform owner, BuildMats m) { M = m; toOwner = owner.worldToLocalMatrix; }

        float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

        public Mesh Build(out Material[] mats)
        {
            mats = null;
            if (V.Count == 0) return null;
            var mesh = new Mesh();
            if (V.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(V);
            mesh.SetNormals(N);
            mesh.SetUVs(0, U);
            mesh.subMeshCount = T.Count;
            mats = new Material[T.Count];
            int i = 0;
            foreach (var kv in T) { mesh.SetTriangles(kv.Value, i); mats[i++] = kv.Key; }
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            mesh.Optimize();
            return mesh;
        }

        List<int> Tris(Material m)
        {
            if (!T.TryGetValue(m, out var l)) T[m] = l = new List<int>();
            return l;
        }

        // ---------- Temel ekleme (xf yerelinde) ----------

        int Vert(Vector3 p, Vector3 n, Vector2 uv)
        {
            V.Add(xf.MultiplyPoint3x4(p));
            N.Add(xf.MultiplyVector(n).normalized);
            U.Add(uv);
            return V.Count - 1;
        }

        /// <summary>Düz çokgen; yüzü "outward" yönüne bakar.</summary>
        void Face(Vector3 outward, Vector3[] p, Vector2[] uv, Material m)
        {
            var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]);
            if (n.sqrMagnitude < 1e-14f && p.Length > 3) n = Vector3.Cross(p[2] - p[0], p[3] - p[0]);
            if (n.sqrMagnitude < 1e-14f) return;
            bool flip = Vector3.Dot(n, outward) < 0;
            n = flip ? -n.normalized : n.normalized;
            int b = V.Count;
            for (int i = 0; i < p.Length; i++) Vert(p[i], n, uv[i]);
            var t = Tris(m);
            for (int i = 1; i < p.Length - 1; i++)
            {
                t.Add(b);
                t.Add(flip ? b + i + 1 : b + i);
                t.Add(flip ? b + i : b + i + 1);
            }
        }

        // ---------- Parça ----------

        public void Emit(MeshFilter f, bool ready)
        {
            var tr = f.transform;
            var mesh = f.sharedMesh;
            var r = f.GetComponent<MeshRenderer>();
            var wp = tr.position;
            rnd = new System.Random(Mathf.RoundToInt(wp.x * 97f) * 73856093 ^ Mathf.RoundToInt(wp.y * 97f) * 19349663 ^ Mathf.RoundToInt(wp.z * 97f) * 83492791);
            if (ready) { Copy(mesh, toOwner * tr.localToWorldMatrix, r.sharedMaterials); return; }

            mat = r.sharedMaterial;
            if (mat == null) return;
            var s = tr.lossyScale;
            s = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            xf = toOwner * Matrix4x4.TRS(tr.position, tr.rotation, Vector3.one);
            if (mesh == MeshGen.Prism()) { Roof(s); return; }
            switch (mesh.name)
            {
                case "Cube": if (M.IsRoof(mat) || mat == M.thatch) RoofSlab(s, tr); else Box(s, tr); break;
                case "Cylinder": Cylinder(s); break;
                case "Sphere": Sphere(s); break;
                case "Capsule": Capsule(s); break;
                default: Generic(mesh, s); break;
            }
        }

        void Copy(Mesh mesh, Matrix4x4 m, Material[] mats)
        {
            var v = mesh.vertices; var n = mesh.normals; var uv = mesh.uv;
            int b = V.Count;
            bool flip = m.determinant < 0;
            var nm = m.inverse.transpose;
            for (int i = 0; i < v.Length; i++)
            {
                V.Add(m.MultiplyPoint3x4(v[i]));
                N.Add(nm.MultiplyVector(n[i]).normalized);
                U.Add(uv.Length > 0 ? uv[i] : Vector2.zero);
            }
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var src = mesh.GetTriangles(s);
                var t = Tris(mats[Mathf.Min(s, mats.Length - 1)]);
                for (int i = 0; i < src.Length; i += 3)
                {
                    t.Add(b + src[i]);
                    t.Add(b + src[i + (flip ? 2 : 1)]);
                    t.Add(b + src[i + (flip ? 1 : 2)]);
                }
            }
        }

        // ---------- Kutu ----------

        void Box(Vector3 size, Transform tr)
        {
            var h = size * 0.5f;
            float min = Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 2f, max = Mathf.Max(h.x, Mathf.Max(h.y, h.z)) * 2f;
            float mid = size.x + size.y + size.z - min - max;
            bool wood = M.IsWood(mat), stone = M.IsStone(mat), plaster = M.IsPlaster(mat);
            float tile = M.Tile(mat), ch = 0f, jit = 0f;
            if ((wood || stone) && min >= 0.07f && mid <= 1.6f)
            {
                ch = Mathf.Min(stone ? 0.035f : 0.02f, min * (stone ? 0.16f : 0.12f));
                jit = Mathf.Min(stone ? 0.02f : 0.008f, min * 0.05f);
                // Önüne yazı yapıştırılan tahta düz kalır, yoksa yazının içinden çıkar
                if (tr.parent != null)
                    foreach (Transform s in tr.parent) if (s.name.StartsWith("Yazı")) jit = 0f;
            }
            int L = h.x >= h.y && h.x >= h.z ? 0 : h.y >= h.z ? 1 : 2;
            var off = new Vector2(R(0, 3), R(0, 3));
            float plank = rnd.Next(8) * 0.2f + 0.1f;

            // Her köşede üç nokta: her yüz için bir tane (pah payı içeride)
            var c = new Vector3[8, 3];
            for (int k = 0; k < 8; k++)
            {
                var q = new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1);
                var j = jit > 0 ? new Vector3(R(-jit, jit), R(-jit, jit), R(-jit, jit)) : Vector3.zero;
                for (int a = 0; a < 3; a++)
                {
                    var p = Vector3.Scale(q, h - Vector3.one * ch);
                    p[a] = q[a] * h[a];
                    c[k, a] = p + j;
                }
            }

            Vector2 Uv(Vector3 p, int a)
            {
                int b = (a + 1) % 3, d = (a + 2) % 3;
                if (wood)
                {
                    // damar en uzun kenar boyunca; ince parçalar tek bir tahtanın içinden alınır
                    int g = L != a ? L : (h[b] > h[d] ? b : d), w = g == b ? d : b;
                    float v = h[w] <= 0.12f ? plank + Mathf.Clamp(p[w], -0.092f, 0.092f) : plank + p[w];
                    return new Vector2((p[g] + off.x) / tile, v / tile);
                }
                int ui = a == 0 ? 2 : 0, vi = a == 1 ? 2 : 1;
                // Sıvada rutubet duvarın dibinde dursun (ev tabanı 0.45 m)
                if (plaster && a != 1) return new Vector2((p[ui] + off.x) / tile, (xf.MultiplyPoint3x4(p).y - 0.45f) / tile);
                return new Vector2((p[ui] + off.x) / tile, (p[vi] + off.y) / tile);
            }
            void Add(Vector3 outward, int a, params Vector3[] p)
            {
                var uv = new Vector2[p.Length];
                for (int i = 0; i < p.Length; i++) uv[i] = Uv(p[i], a);
                Face(outward, p, uv, mat);
            }

            for (int a = 0; a < 3; a++)
            {
                int A = 1 << a, B = 1 << ((a + 1) % 3), D = 1 << ((a + 2) % 3);
                for (int s = 0; s < 2; s++)
                {
                    int q = s * A;
                    var o = Vector3.zero; o[a] = s == 0 ? -1 : 1;
                    Add(o, a, c[q, a], c[q | B, a], c[q | B | D, a], c[q | D, a]);
                }
            }
            if (ch <= 0f) return;
            for (int a = 0; a < 3; a++)
            {
                int b = (a + 1) % 3, d = (a + 2) % 3;
                for (int k = 0; k < 4; k++)
                {
                    int k0 = ((k & 1) != 0 ? 1 << b : 0) | ((k & 2) != 0 ? 1 << d : 0), k1 = k0 | 1 << a;
                    var o = Vector3.zero; o[b] = (k & 1) != 0 ? 1 : -1; o[d] = (k & 2) != 0 ? 1 : -1;
                    Add(o, b, c[k0, b], c[k1, b], c[k1, d], c[k0, d]);
                }
            }
            for (int k = 0; k < 8; k++)
                Add(new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1), 0, c[k, 0], c[k, 1], c[k, 2]);
        }

        // ---------- Yuvarlaklar ----------

        static int Sides(float d) => d < 0.035f ? 4 : d < 0.09f ? 6 : d < 0.35f ? 8 : d < 0.9f ? 12 : 16;

        /// <summary>Halkalardan dönel ağ. prof: (yarıçap çarpanı, y, normalin y'si), alttan üste.</summary>
        void Rings(Vector3[] prof, float rx, float rz, int n, bool capLow, bool capHigh)
        {
            bool wood = M.IsWood(mat);
            float tile = M.Tile(mat), circ = Mathf.PI * (rx + rz);
            float turns = Mathf.Max(0.25f, Mathf.Round(circ / tile * 4f) / 4f), plank = rnd.Next(8) * 0.125f + 0.01f, off = R(0, 2);
            int b = V.Count;
            float len = 0;
            for (int i = 0; i < prof.Length; i++)
            {
                if (i > 0) len += Mathf.Sqrt(Mathf.Pow((prof[i].x - prof[i - 1].x) * rx, 2) + Mathf.Pow(prof[i].y - prof[i - 1].y, 2));
                for (int k = 0; k <= n; k++)
                {
                    float a = k * Mathf.PI * 2f / n, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                    float side = Mathf.Sqrt(Mathf.Max(0, 1 - prof[i].z * prof[i].z));
                    var uv = wood ? new Vector2((len + off) / tile, plank + 0.105f * Mathf.Abs(2f * k / n - 1f))
                                  : new Vector2((float)k / n * turns + off, len / tile);
                    Vert(new Vector3(cs * rx * prof[i].x, prof[i].y, sn * rz * prof[i].x), new Vector3(cs * side, prof[i].z, sn * side), uv);
                }
            }
            var t = Tris(mat);
            for (int i = 0; i < prof.Length - 1; i++)
                for (int k = 0; k < n; k++)
                {
                    int p = b + i * (n + 1) + k, q = p + n + 1;
                    if (prof[i].x > 1e-4f) { t.Add(p); t.Add(q); t.Add(p + 1); }
                    if (prof[i + 1].x > 1e-4f) { t.Add(p + 1); t.Add(q); t.Add(q + 1); }
                }
            var cap = mat == M.bark ? M.wood : mat; // kesik kütük uçları açık renk
            float ct = M.Tile(cap);
            void Cap(int i, float y)
            {
                var p = new Vector3[n]; var uv = new Vector2[n];
                for (int k = 0; k < n; k++)
                {
                    float a = k * Mathf.PI * 2f / n;
                    p[k] = new Vector3(Mathf.Cos(a) * rx * prof[i].x, prof[i].y, Mathf.Sin(a) * rz * prof[i].x);
                    uv[k] = new Vector2((p[k].x + off) / ct, p[k].z / ct);
                }
                Face(new Vector3(0, y, 0), p, uv, cap);
            }
            if (capLow) Cap(0, -1f);
            if (capHigh) Cap(prof.Length - 1, 1f);
        }

        // Unity silindiri 2 birim boyunda
        void Cylinder(Vector3 s) =>
            Rings(new[] { new Vector3(1, -s.y, 0), new Vector3(1, s.y, 0) }, s.x / 2, s.z / 2, Sides(Mathf.Max(s.x, s.z)), true, true);

        void Sphere(Vector3 s)
        {
            float d = Mathf.Max(s.x, Mathf.Max(s.y, s.z));
            int n = d < 0.08f ? 6 : d < 0.35f ? 8 : d < 1f ? 12 : 14, m = d < 0.08f ? 3 : d < 0.35f ? 5 : 7;
            var p = new Vector3[m + 1];
            for (int i = 0; i <= m; i++)
            {
                float a = -Mathf.PI / 2 + Mathf.PI * i / m;
                p[i] = new Vector3(i == 0 || i == m ? 0 : Mathf.Cos(a), Mathf.Sin(a) * s.y / 2, Mathf.Sin(a));
            }
            Rings(p, s.x / 2, s.z / 2, n, false, false);
        }

        void Capsule(Vector3 s)
        {
            // Unity kapsülü: yarıçap 0.5, boy 2 (yarım küreler dahil)
            int n = Mathf.Max(6, Sides(Mathf.Max(s.x, s.z)));
            var p = new List<Vector3>();
            for (int i = 0; i <= 3; i++) { float a = -Mathf.PI / 2 * (1 - i / 3f); p.Add(new Vector3(i == 0 ? 0 : Mathf.Cos(a), (-0.5f + 0.5f * Mathf.Sin(a)) * s.y, Mathf.Sin(a))); }
            for (int i = 0; i <= 3; i++) { float a = Mathf.PI / 2 * i / 3f; p.Add(new Vector3(i == 3 ? 0 : Mathf.Cos(a), (0.5f + 0.5f * Mathf.Sin(a)) * s.y, Mathf.Sin(a))); }
            Rings(p.ToArray(), s.x / 2, s.z / 2, n, false, false);
        }

        /// <summary>Koni, piramit, kaya...: her üçgen baktığı yöne göre ölçülü dokulanır.</summary>
        void Generic(Mesh mesh, Vector3 s)
        {
            var v = mesh.vertices; var nr = mesh.normals; var tr = mesh.triangles;
            float tile = M.Tile(mat);
            var t = Tris(mat);
            for (int i = 0; i < tr.Length; i += 3)
            {
                var p = new Vector3[3];
                for (int k = 0; k < 3; k++) p[k] = Vector3.Scale(v[tr[i + k]], s);
                var fn = Vector3.Cross(p[1] - p[0], p[2] - p[0]);
                if (fn.sqrMagnitude < 1e-12f) continue;
                var an = new Vector3(Mathf.Abs(fn.x), Mathf.Abs(fn.y), Mathf.Abs(fn.z));
                int a = an.x > an.y && an.x > an.z ? 0 : an.y > an.z ? 1 : 2;
                for (int k = 0; k < 3; k++)
                {
                    var n = nr[tr[i + k]];
                    n = new Vector3(n.x / Mathf.Max(s.x, 1e-4f), n.y / Mathf.Max(s.y, 1e-4f), n.z / Mathf.Max(s.z, 1e-4f));
                    t.Add(Vert(p[k], n, new Vector2(p[k][a == 0 ? 2 : 0], p[k][a == 1 ? 2 : 1]) / tile));
                }
            }
        }

        // ---------- Çatı ----------

        /// <summary>Tek eğimli küçük çatı (saçak, sundurma, ek bina): altı tahta, üstü kiremit sıraları.</summary>
        void RoofSlab(Vector3 s, Transform tr)
        {
            var tiles = mat;
            mat = M.darkWood;
            Box(s, tr);
            mat = tiles;
            bool thatch = mat == M.thatch, alongX = Mathf.Abs(tr.right.y) > Mathf.Abs(tr.forward.y);
            float down = (alongX ? tr.right.y : tr.forward.y) > 0 ? -1f : 1f; // alçak uç hangi yanda
            float run = alongX ? s.x : s.z, L = alongX ? s.z : s.x, tile = M.Tile(mat), lip = thatch ? 0.1f : 0.04f;
            int rows = Mathf.Max(1, Mathf.RoundToInt(run / (thatch ? 0.55f : 0.25f))), seg = Mathf.Clamp(Mathf.CeilToInt(L / 1.5f), 1, 8), texRow = rnd.Next(8);
            float step = run / rows, off = R(0, 2);
            Vector3 P(float d, float z, float up) // d: alçak uçtan yukarı
            {
                float q = down * (run / 2 - d);
                return alongX ? new Vector3(q, s.y / 2 + up, z) : new Vector3(z, s.y / 2 + up, q);
            }
            var outward = alongX ? new Vector3(down, 0, 0) : new Vector3(0, 0, down);
            var side = alongX ? Vector3.forward : Vector3.right;
            for (int i = 0; i < rows; i++)
            {
                float d0 = i * step - (i == 0 ? 0.05f : 0f), d1 = Mathf.Min((i + 1) * step + 0.02f, run);
                float v0 = thatch ? d0 / tile : (texRow + i) * 0.25f / tile, v1 = thatch ? d1 / tile : (texRow + i + 1) * 0.25f / tile;
                var lift = new float[seg + 1];
                for (int g = 0; g <= seg; g++) lift[g] = lip * R(0.75f, 1.35f);
                for (int g = 0; g < seg; g++)
                {
                    float z0 = -L / 2 + L * g / seg, z1 = -L / 2 + L * (g + 1) / seg, u0 = (z0 + off) / tile, u1 = (z1 + off) / tile;
                    var a = P(d0, z0, lift[g]); var b = P(d0, z1, lift[g + 1]); var c = P(d1, z1, 0.006f); var e = P(d1, z0, 0.006f);
                    Face(Vector3.up, new[] { a, b, c, e }, new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u0, v1) }, mat);
                    Face(outward, new[] { P(d0, z0, -0.01f), P(d0, z1, -0.01f), b, a },
                         new[] { new Vector2(u0, v0 + 0.004f), new Vector2(u1, v0 + 0.004f), new Vector2(u1, v0 + 0.02f), new Vector2(u0, v0 + 0.02f) }, mat);
                    if (g == 0) Face(-side, new[] { a, e, P(d0, z0, 0f) }, new[] { new Vector2(u0, v0), new Vector2(u0, v1), new Vector2(u0 + 0.02f, v0) }, mat);
                    if (g == seg - 1) Face(side, new[] { b, c, P(d0, z1, 0f) }, new[] { new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u1 + 0.02f, v0) }, mat);
                }
            }
        }

        /// <summary>
        /// Beşik çatı: üst üste binen kiremit sıraları, ortası hafif çökmüş sırt, mahya kapakları.
        /// Prizmanın yerelinde sırt z boyunca; s = (açıklık, yükseklik, uzunluk).
        /// </summary>
        void Roof(Vector3 s)
        {
            float W = s.x / 2, H = s.y, L = s.z, slope = Mathf.Sqrt(W * W + H * H);
            bool thatch = mat == M.thatch, big = slope > 1.2f;
            float tile = M.Tile(mat), pitch = thatch ? 0.55f : 0.25f, lip = thatch ? 0.11f : 0.04f;
            if (!big) { pitch *= 0.5f; lip *= 0.5f; }
            int rows = Mathf.Max(2, Mathf.RoundToInt(slope / pitch)), seg = Mathf.Clamp(Mathf.CeilToInt(L / 1.5f), 1, 8);
            float step = slope / rows, over = big ? 0.07f : 0.02f;
            float sag = L > 3f ? L * R(0.012f, 0.034f) : 0f, lean = R(-0.25f, 0.25f), off = R(0, 2);
            int texRow = rnd.Next(8);
            float Sag(float z) { float q = Mathf.Clamp(2f * z / L, -1f, 1f); return sag * (1 - q * q) * (1 + lean * q); }

            foreach (float sd in new[] { -1f, 1f })
            {
                var nrm = new Vector3(sd * H, W, 0).normalized;
                Vector3 P(float d, float z, float up)
                {
                    float k = d / slope;
                    return new Vector3(sd * W * (1 - k), H * k - Sag(z) * Mathf.Clamp01(k), z) + nrm * up;
                }
                for (int i = 0; i < rows; i++)
                {
                    float d0 = i * step - (i == 0 ? over : 0), d1 = Mathf.Min((i + 1) * step + 0.02f, slope), low = i == 0 ? -0.03f : -0.005f;
                    float v0 = thatch ? d0 / tile : (texRow + i) * 0.25f / tile, v1 = thatch ? d1 / tile : (texRow + i + 1) * 0.25f / tile;
                    var lift = new float[seg + 1];
                    for (int g = 0; g <= seg; g++) lift[g] = lip * R(0.75f, 1.35f);
                    for (int g = 0; g < seg; g++)
                    {
                        float z0 = -L / 2 + L * g / seg, z1 = -L / 2 + L * (g + 1) / seg;
                        float u0 = (z0 * -sd + off) / tile, u1 = (z1 * -sd + off) / tile;
                        var a = P(d0, z0, lift[g]); var b = P(d0, z1, lift[g + 1]); var c = P(d1, z1, 0.006f); var e = P(d1, z0, 0.006f);
                        Face(nrm, new[] { a, b, c, e }, new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u0, v1) }, mat);
                        Face(new Vector3(sd, -0.4f, 0), new[] { P(d0, z0, low), P(d0, z1, low), b, a },
                             new[] { new Vector2(u0, v0 + 0.004f), new Vector2(u1, v0 + 0.004f), new Vector2(u1, v0 + 0.02f), new Vector2(u0, v0 + 0.02f) }, mat);
                        // uçlarda kiremit kalınlığı
                        if (g == 0) Face(Vector3.back, new[] { a, e, P(d0, z0, -0.03f) }, new[] { new Vector2(u0, v0), new Vector2(u0, v1), new Vector2(u0 + 0.02f, v0) }, mat);
                        if (g == seg - 1) Face(Vector3.forward, new[] { b, c, P(d0, z1, -0.03f) }, new[] { new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u1 + 0.02f, v0) }, mat);
                    }
                }
            }

            // Alt yüz (saçak altı tahtası) ve üçgen alınlar
            var wood = M.darkWood;
            float wt = M.Tile(wood);
            Face(Vector3.down, new[] { new Vector3(-W, 0, -L / 2), new Vector3(W, 0, -L / 2), new Vector3(W, 0, L / 2), new Vector3(-W, 0, L / 2) },
                 new[] { new Vector2(-L / 2, -W) / wt, new Vector2(-L / 2, W) / wt, new Vector2(L / 2, W) / wt, new Vector2(L / 2, -W) / wt }, wood);
            foreach (float e in new[] { -1f, 1f })
                Face(new Vector3(0, 0, e), new[] { new Vector3(-W, 0, e * L / 2), new Vector3(W, 0, e * L / 2), new Vector3(0, H, e * L / 2) },
                     new[] { new Vector2(0, -W) / wt, new Vector2(0, W) / wt, new Vector2(H, 0) / wt }, wood);

            // Mahya kapakları
            float cl = thatch ? L / seg : big ? 0.48f : 0.2f, cw = thatch ? (big ? 0.4f : 0.12f) : big ? 0.17f : 0.07f;
            int caps = Mathf.Max(1, Mathf.RoundToInt((L + 0.06f) / cl));
            cl = (L + 0.06f) / caps;
            float dip = cw * H / W * 0.8f, rise = thatch ? (big ? 0.14f : 0.05f) : big ? 0.075f : 0.035f, tail = thatch ? rise : rise * 0.65f;
            for (int i = 0; i < caps; i++)
            {
                float z0 = -L / 2 - 0.03f + i * cl, z1 = z0 + cl + (thatch ? 0f : 0.05f);
                float y0 = H - Sag(z0) + rise, y1 = H - Sag(z1) + tail, x = thatch ? 0f : R(-0.012f, 0.012f), uo = R(0, 1);
                foreach (float sd in new[] { -1f, 1f })
                {
                    var p = new[] { new Vector3(x, y0, z0), new Vector3(x, y1, z1), new Vector3(x + sd * cw, y1 - dip, z1), new Vector3(x + sd * cw, y0 - dip, z0) };
                    var uv = thatch
                        ? new[] { new Vector2(z0 / tile, 0.4f), new Vector2(z1 / tile, 0.4f), new Vector2(z1 / tile, 0f), new Vector2(z0 / tile, 0f) }
                        : new[] { new Vector2(uo, 0.11f), new Vector2(uo + 0.1f, 0.11f), new Vector2(uo + 0.1f, 0.02f), new Vector2(uo, 0.02f) };
                    Face(new Vector3(sd * dip, cw, 0), p, uv, mat);
                    Face(new Vector3(sd, -1f, 0), new[] { p[3], p[2], p[2] + Vector3.down * 0.05f, p[3] + Vector3.down * 0.05f },
                         new[] { uv[3], uv[2], uv[2] + Vector2.up * 0.01f, uv[3] + Vector2.up * 0.01f }, mat);
                }
                foreach (bool end in new[] { false, true })
                {
                    if (end && i < caps - 1) continue;
                    var f = new Vector3(x, end ? y1 : y0, end ? z1 : z0);
                    Face(end ? Vector3.forward : Vector3.back,
                         new[] { f, f + new Vector3(cw, -dip, 0), f + new Vector3(0, -dip - 0.04f, 0), f + new Vector3(-cw, -dip, 0) },
                         new[] { new Vector2(uo, .1f), new Vector2(uo + .05f, .05f), new Vector2(uo, .03f), new Vector2(uo - .05f, .05f) }, mat);
                }
            }
        }
    }
}
