using UnityEngine;

/// <summary>Dükkânın tezgâhını, raflarını, tabelasını ve Yaşlı Hüsnü'yü Blender modelleriyle değiştirir.</summary>
public static partial class ModelSkinner
{
    static partial void SwapOther(Transform t)
    {
        switch (t.name)
        {
            case "Dükkân": SwapShop(t); break;
            case "Yaşlı Hüsnü": Replace(t, "Dukkan/Husnu"); break;
            default: SwapMap(t); break;
        }
    }

    static partial void SwapMap(Transform t);

    /// <summary>Ölçüler PropFactory.Shop ile aynı: fz = evin ön duvarının hemen önü.</summary>
    static void SwapShop(Transform t)
    {
        const float fz = 2.1f;
        foreach (var p in new[] { "Tezgah", "RafSol", "RafSag", "Tabela", "AsiliEsya", "SepetPatates", "SepetElma" })
            if (!Has("Dukkan/" + p)) return; // eksik parça varsa eski dükkân kalsın

        // Saçak, direkler ve yazı kalır; tezgâhın çarpışma kutusu ve ShopCounter'ı da yerinde durur
        foreach (var c in Kids(t))
            if (c.name != "Saçak" && !c.name.StartsWith("Yazı") && Mat(c) != M.timber) Hide(c);

        Put(t, "Dukkan/Tezgah", new Vector3(0, 0, fz + 0.9f));
        Put(t, "Dukkan/RafSol", new Vector3(-2.6f, 0, fz + 0.1f));
        Put(t, "Dukkan/RafSag", new Vector3(2.6f, 0, fz + 0.1f));
        Put(t, "Dukkan/Tabela", new Vector3(0, 3.6f, fz + 2.15f));
        Put(t, "Dukkan/AsiliEsya", new Vector3(0, 3.1f, fz + 2.0f));
        Put(t, "Dukkan/SepetPatates", OnGround(t, -2.1f, fz + 1.1f), new Vector3(0, 25, 0));
        Put(t, "Dukkan/SepetElma", OnGround(t, 2.1f, fz + 1.05f), new Vector3(0, -40, 0));

        foreach (var c in Kids(t))
        {
            if (c.name != "Çuval") continue;
            var p = c.localPosition;
            if (p.x > 0) p = new Vector3(3.35f, 0, fz + 0.8f); // odun yığınının içinde kalıyordu
            c.localPosition = OnGround(t, p.x, p.z);
        }
        // Rafların arkasında kalan çiçek kutuları rafın içinden çıkmasın
        foreach (var w in t.GetComponentsInChildren<Transform>())
        {
            if (w == null || w.name != "Pencere" || t.InverseTransformPoint(w.position).z < 1f) continue;
            var k = Kids(w);
            for (int n = 5; n < k.Count; n++)
                if (k[n].name == "Kepenk") n++;
                else if (Mat(k[n]) == M.leaves || Mat(k[n]) == M.wood && Mathf.Abs(Mathf.DeltaAngle(0, k[n].localEulerAngles.z)) < 5f) Hide(k[n]);
        }
    }

    /// <summary>Eğimli yerde eşya toprağa gömülmesin: yüksekliği araziden alır.</summary>
    static Vector3 OnGround(Transform t, float x, float z)
    {
        var p = new Vector3(x, 0, z);
        var ter = Terrain.activeTerrain;
        if (ter == null) return p;
        var w = t.TransformPoint(p);
        w.y = ter.SampleHeight(w) + ter.transform.position.y;
        return t.InverseTransformPoint(w);
    }
}
