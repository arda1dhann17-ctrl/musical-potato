using System.Collections.Generic;
using UnityEngine;

/// <summary>Orman, mezarlık, çiftlik, kuyu, fener direği, sandık, köylü ve yaratık modelleri (Models/Harita).</summary>
public static partial class ModelSkinner
{
    /// <summary>Bu adı taşıyan nesneler birleştirilmez: aynı ağacı yüzlerce kez çizmek (instancing) daha ucuz.</summary>
    public const string NatureName = "Doğa Modeli";

    static partial void SwapMap(Transform t)
    {
        switch (t.name)
        {
            // Orman
            case "Çam": Nature(t, "Harita/Cam", 3); break;
            case "Kuru Ağaç": Nature(t, "Harita/KuruAgac", 3); break;
            case "Ağaç": Nature(t, "Harita/Agac", 2); break;
            case "Çalı": Nature(t, "Harita/Cali", 2, 0.02f); break;
            case "Kaya": SwapRock(t); break;
            case "Kütük": SwapOwn(t, "Harita/Kutuk"); break;
            case "Devrik Kütük":
                var log = t.childCount > 0 ? t.GetChild(0).localScale.y * 2f : 4f;
                SwapOwn(t, "Harita/DevrikKutuk", new Vector3(1, 1, log / 4f));
                break;
            // Mezarlık
            case "Mezar": SwapGrave(t); break;
            case "Açık Mezar": Replace(t, "Harita/AcikMezar"); break;
            case "Çan":
            case "Düşmüş Çan": Replace(t, "Harita/Can"); break;
            // Çiftlik
            case "Korkuluk":
                bool crow = false;
                foreach (Transform c in t) if (Mat(c) == M.monsterSocket && c.localPosition.x > 0.5f) crow = true;
                SwapOwn(t, crow ? "Harita/KorkulukKarga" : "Harita/Korkuluk");
                break;
            case "Saman Balyası": Replace(t, "Harita/SamanBalya"); break;
            case "Saman Yığını": SwapOwn(t, "Harita/SamanYigini"); break;
            case "Kasa": SwapOwn(t, "Harita/ArabaKasa"); break;
            case "Teker": Replace(t, "Harita/Teker"); break;
            case "Odun Yığını": SwapWoodPile(t); break;
            // Köy
            case "Bank": Replace(t, "Harita/Bank"); break;
            case "Eski Bebek": Replace(t, "Harita/Bebek"); break;
            case "Yıkık":
                if (t.Find("Kova") != null) Replace(t, "Harita/KuyuKirik");
                else if (t.Find("Devrik Üst") != null) Replace(t, "Harita/LambaKirik");
                break;
            case "Onarılmış":
                if (t.parent.Find("Yıkık/Kova") != null) SwapOwn(t, "Harita/KuyuSaglam");
                else if (t.parent.Find("Yıkık/Devrik Üst") != null) SwapOwn(t, "Harita/LambaDirek");
                break;
            case "Gövde": SwapBody(t); break;
            default:
                var box = t.GetComponent<Container>();
                if (box != null) SwapContainer(t, box.kind);
                else if (t.name == "Fıçı") SwapContainer(t, ContainerKind.Fici);
                break;
        }
    }

    /// <summary>Sadece doğrudan altındaki parçaları gizler; "Balta", "Asılı Fener" gibi alt gruplar kalır.</summary>
    static bool SwapOwn(Transform t, string rel, Vector3? scale = null, string altKey = null, Material altMat = null)
    {
        if (!Has(rel)) return false;
        foreach (var c in Kids(t))
            if (c.childCount == 0 && Mat(c) != M.candle) Hide(c);
        return Put(t, rel, Vector3.zero, default, scale, null, altKey, altMat);
    }

    /// <summary>Ağaç ve çalılar: yakında ayrıntılı, uzakta hafif model, sisin içinde hiç çizilmez.</summary>
    static void Nature(Transform t, string rel, int count, float cull = 0.055f)
    {
        string near = rel + (1 + Mathf.FloorToInt(Hash(t) * 0.999f * count)), far = near + "_Uzak";
        if (!Has(near)) return;
        HideAll(t);
        var root = new GameObject(NatureName).transform;
        root.SetParent(t, false);
        var lods = new List<LOD>();
        Renderer Add(string r)
        {
            Put(root, r, Vector3.zero);
            var got = root.GetChild(root.childCount - 1).GetComponentInChildren<MeshRenderer>();
            foreach (var m in got.sharedMaterials) if (!m.enableInstancing) m.enableInstancing = true;
            return got;
        }
        var first = Add(near);
        if (Has(far))
        {
            lods.Add(new LOD(0.3f, new[] { first }));
            var second = Add(far);
            second.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lods.Add(new LOD(cull, new[] { second }));
        }
        else lods.Add(new LOD(cull, new[] { first }));
        var g = root.gameObject.AddComponent<LODGroup>();
        g.SetLODs(lods.ToArray());
        g.RecalculateBounds();
    }

    static void SwapRock(Transform t)
    {
        string rel = "Harita/Kaya" + (1 + Mathf.FloorToInt(Hash(t) * 3.999f));
        if (!Has(rel)) return;
        bool mossy = Mat(t) == M.moss;
        Hide(t);
        var root = new GameObject(NatureName).transform;
        root.SetParent(t, false);
        Put(root, rel, Vector3.zero, default, null, null, mossy ? "Kaya" : null, M.mossStone);
        var r = root.GetComponentInChildren<MeshRenderer>();
        r.sharedMaterial.enableInstancing = true;
        var g = root.gameObject.AddComponent<LODGroup>();
        g.SetLODs(new[] { new LOD(0.015f, new Renderer[] { r }) });
        g.RecalculateBounds();
    }

    static void SwapGrave(Transform t)
    {
        if (t.childCount == 0) return;
        var s = t.GetChild(0).localScale;
        int kind = s.y > 1f ? 2 : s.y > 0.6f ? 1 : s.z < 1f ? 3 : 4;
        bool mossy = false;
        foreach (Transform c in t) if (Mat(c) == M.moss) mossy = true;
        SwapOwn(t, "Harita/Mezar" + kind, null, mossy ? "Mezar" : null, M.mossStone);
    }

    static void SwapWoodPile(Transform t)
    {
        if (!Has("Harita/Odun1") || !Has("Harita/Odun2")) return;
        foreach (var c in Kids(t))
        {
            if (!IsMesh(c, "Cylinder")) continue;
            float d = c.localScale.x;
            Put(t, Hash(c, 11) < 0.5f ? "Harita/Odun1" : "Harita/Odun2", c.localPosition, c.localEulerAngles, new Vector3(d, c.localScale.y * 2f, d));
            Hide(c);
        }
    }

    static void SwapContainer(Transform t, ContainerKind kind)
    {
        string body, lid;
        switch (kind)
        {
            case ContainerKind.Sandik: body = "Harita/SandikGovde"; lid = "Harita/SandikKapak"; break;
            case ContainerKind.KilitliSandik: body = "Harita/KilitliSandikGovde"; lid = "Harita/KilitliSandikKapak"; break;
            case ContainerKind.Fici: body = "Harita/FiciGovde"; lid = "Harita/FiciKapak"; break;
            default: return; // dolap, çekmece ve odunluk dokulu kutularla iyi duruyor
        }
        if (!Has(body) || !Has(lid)) return;
        var pivot = t.Find("Kapak"); // oyunun açtığı kapak: yeri ve dönüşü aynı kalır
        SwapOwn(t, body);
        if (pivot != null) SwapOwn(pivot, lid);
        else Put(t, lid, new Vector3(0, 1.01f, 0)); // süs fıçısı
    }

    static void SwapBody(Transform t)
    {
        var p = t.parent;
        if (p == null) return;
        if (p.GetComponent<Npc>() != null)
        {
            string rel = t.localScale.x < 0.9f ? "Harita/Ayse" : "Harita/Mehmet";
            if (!Has(rel)) return;
            // Modeller gerçek boyunda yapıldı; çocuk grubunun küçültmesi geri alınır
            SwapOwn(t, rel, Vector3.one / t.localScale.x);
            var lamp = t.Find("Fener");
            if (lamp != null) Replace(lamp, "Evler/Fener", new Vector3(0, -0.02f, 0), default, 0.6f);
        }
        else if (p.GetComponent<WeepingWoman>() != null) Replace(t, "Harita/AglayanKadin");
        else if (p.GetComponent<Crawler>() != null) Replace(t, "Harita/Surunen");
        else if (p.GetComponent<Mimic>() != null && Has("Harita/Taklitci"))
        {
            foreach (var f in t.GetComponentsInChildren<MeshFilter>(true))
                if (Mat(f.transform) != M.monsterEye) Strip(f); // parlayan gözler kalır
            Put(t, "Harita/Taklitci", Vector3.zero);
        }
    }

    // ================= KISA OTLAR =================

    /// <summary>Yolların, evlerin ve taşların dışına kısa ot serper. Saklanılan uzun çimenlerden ayrıdır, oyunu etkilemez.</summary>
    public static void GrowGrass(Terrain terrain)
    {
        var tex = ModelLibrary.Tex("Harita/Ot");
        if (terrain == null || tex == null) return;
        var d = terrain.terrainData;
        const int res = 512;
        d.SetDetailResolution(res, 16);
        d.SetDetailScatterMode(DetailScatterMode.InstanceCountMode); // sayılar doğrudan ot sayısı
        d.detailPrototypes = new[]
        {
            new DetailPrototype
            {
                usePrototypeMesh = false, prototypeTexture = tex, renderMode = DetailRenderMode.Grass,
                minWidth = 0.35f, maxWidth = 0.6f, minHeight = 0.16f, maxHeight = 0.34f, noiseSpread = 0.4f,
                healthyColor = new Color(0.62f, 0.68f, 0.46f), dryColor = new Color(0.7f, 0.6f, 0.4f),
            },
        };
        Physics.SyncTransforms();
        var rnd = new System.Random(77);
        var map = new int[res, res];
        var alpha = d.GetAlphamaps(0, 0, d.alphamapWidth, d.alphamapHeight);
        var origin = terrain.transform.position;
        for (int z = 0; z < res; z++)
            for (int x = 0; x < res; x++)
            {
                float u = (x + 0.5f) / res, v = (z + 0.5f) / res;
                var p = origin + new Vector3(u * d.size.x, 0, v * d.size.z);
                if (p.x * p.x + p.z * p.z > 115f * 115f) continue; // harita dışındaki tepeler
                int az = Mathf.Min((int)(v * d.alphamapHeight), d.alphamapHeight - 1), ax = Mathf.Min((int)(u * d.alphamapWidth), d.alphamapWidth - 1);
                float want = alpha[az, ax, 0] * 2.2f + alpha[az, ax, 2] * 0.5f - alpha[az, ax, 1] * 2.5f;
                want *= 0.4f + 1.1f * Mathf.PerlinNoise(p.x * 0.13f + 40f, p.z * 0.13f + 70f);
                int n = Mathf.FloorToInt(Mathf.Max(0f, want) + (float)rnd.NextDouble());
                if (n == 0) continue;
                p.y = d.GetInterpolatedHeight(u, v) + origin.y;
                // Üstünde bina, çit ya da taş varsa ot çıkmaz
                if (Physics.Raycast(p + Vector3.up * 14f, Vector3.down, out var hit, 13.85f, ~0, QueryTriggerInteraction.Ignore) && !(hit.collider is TerrainCollider)) continue;
                map[z, x] = Mathf.Min(n, 4);
            }
        d.SetDetailLayer(0, 0, 0, map);
        d.wavingGrassAmount = 0.25f;
        d.wavingGrassSpeed = 0.35f;
        d.wavingGrassStrength = 0.4f;
        d.wavingGrassTint = new Color(0.75f, 0.75f, 0.7f);
        terrain.detailObjectDistance = 26f;
        terrain.detailObjectDensity = 1f;
        UnityEditor.EditorUtility.SetDirty(d);
    }
}
