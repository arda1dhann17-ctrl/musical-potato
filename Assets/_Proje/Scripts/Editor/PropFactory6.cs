using UnityEngine;
using static Shapes;

/// <summary>Aşama 6: bölge yaratıklarının görünüşleri ve dedenin konağının içi.</summary>
public static partial class PropFactory
{
    /// <summary>Ağlayan kadın: uzun beyaz elbise, yüzüne kapanmış eller, öne dökülmüş siyah saçlar. Çarpışması yok.</summary>
    public static GameObject WeepingWomanBody(Transform t)
    {
        var g = Group(t, "Gövde", Vector3.zero);
        Cyl(g, new Vector3(0, 0.55f, 0), 0.75f, 1.1f, M.clothWhite);
        Cyl(g, new Vector3(0, 0.05f, 0), 0.85f, 0.1f, M.clothWhite);
        Capsule(g, new Vector3(0, 1.35f, 0), new Vector3(0.42f, 0.45f, 0.3f), M.clothWhite);
        Ball(g, new Vector3(0, 1.92f, 0.05f), new Vector3(0.24f, 0.3f, 0.26f), M.monsterSkin);
        // Saç: başın üstünden yüzün önüne dökülür
        Ball(g, new Vector3(0, 2.0f, 0.0f), new Vector3(0.3f, 0.26f, 0.3f), M.ash);
        Box(g, new Vector3(0, 1.72f, 0.14f), new Vector3(0.26f, 0.55f, 0.04f), M.ash, new Vector3(-6f, 0, 0));
        Box(g, new Vector3(0, 1.62f, -0.12f), new Vector3(0.3f, 0.8f, 0.05f), M.ash);
        // Kollar: dirsekler önde, eller yüzde
        foreach (var sx in new[] { -1f, 1f })
        {
            Capsule(g, new Vector3(sx * 0.2f, 1.5f, 0.12f), new Vector3(0.08f, 0.22f, 0.08f), M.clothWhite, new Vector3(-60f, 0, sx * 15f));
            Capsule(g, new Vector3(sx * 0.09f, 1.8f, 0.22f), new Vector3(0.07f, 0.16f, 0.07f), M.monsterSkin, new Vector3(-10f, 0, sx * -20f));
            Ball(g, new Vector3(sx * 0.06f, 1.92f, 0.2f), new Vector3(0.08f, 0.11f, 0.05f), M.monsterSkin);
        }
        return g.gameObject;
    }

    /// <summary>Taklitçi: kambur, uzun kollu, solgun yüzlü karanlık bir gölge.</summary>
    public static GameObject MimicBody(Transform t)
    {
        var g = Group(t, "Gövde", Vector3.zero);
        foreach (var sx in new[] { -1f, 1f })
            Capsule(g, new Vector3(sx * 0.18f, 0.6f, 0), new Vector3(0.1f, 0.6f, 0.1f), M.monsterCloth, new Vector3(0, 0, sx * 6f));
        Capsule(g, new Vector3(0, 1.6f, 0.25f), new Vector3(0.45f, 0.6f, 0.35f), M.monsterCloth, new Vector3(45f, 0, 0));
        Ball(g, new Vector3(0, 1.95f, 0.75f), new Vector3(0.26f, 0.32f, 0.28f), M.monsterSkin);
        foreach (var sx in new[] { -0.06f, 0.06f }) Ball(g, new Vector3(sx, 1.98f, 0.88f), new Vector3(0.05f, 0.04f, 0.02f), M.monsterEye);
        Box(g, new Vector3(0, 1.84f, 0.89f), new Vector3(0.12f, 0.03f, 0.01f), M.monsterMouth);
        foreach (var sx in new[] { -1f, 1f })
        {
            Capsule(g, new Vector3(sx * 0.35f, 1.3f, 0.45f), new Vector3(0.07f, 0.55f, 0.07f), M.monsterSkin, new Vector3(-25f, 0, sx * 8f));
            for (int f = 0; f < 3; f++)
                Capsule(g, new Vector3(sx * (0.38f + f * 0.03f), 0.68f, 0.68f + f * 0.02f), new Vector3(0.02f, 0.12f, 0.02f), M.monsterBone, new Vector3(-30f, 0, 0));
        }
        return g.gameObject;
    }

    /// <summary>Sürünen: yere yapışık uzun gövde, kırık açılı uzuvlar, gözsüz ağız.</summary>
    public static GameObject CrawlerBody(Transform t)
    {
        var g = Group(t, "Gövde", Vector3.zero);
        Capsule(g, new Vector3(0, 0.35f, 0), new Vector3(0.45f, 0.9f, 0.35f), M.monsterSkin, new Vector3(90f, 0, 0));
        for (int i = 0; i < 6; i++) Ball(g, new Vector3(0, 0.55f, -0.6f + i * 0.22f), new Vector3(0.08f, 0.08f, 0.1f), M.monsterBone);
        Ball(g, new Vector3(0, 0.38f, 0.95f), new Vector3(0.3f, 0.26f, 0.34f), M.monsterSkin);
        Box(g, new Vector3(0, 0.3f, 1.1f), new Vector3(0.2f, 0.08f, 0.04f), M.monsterMouth);
        for (int k = -2; k <= 2; k++) Box(g, new Vector3(k * 0.035f, 0.33f, 1.11f), new Vector3(0.012f, 0.05f, 0.01f), M.monsterTeeth);
        foreach (var z in new[] { 0.55f, 0f, -0.55f })
            foreach (var sx in new[] { -1f, 1f })
            {
                Capsule(g, new Vector3(sx * 0.4f, 0.55f, z), new Vector3(0.07f, 0.3f, 0.07f), M.monsterSkin, new Vector3(0, 0, sx * -55f));
                Capsule(g, new Vector3(sx * 0.68f, 0.28f, z + 0.1f), new Vector3(0.06f, 0.3f, 0.06f), M.monsterSkin, new Vector3(20f, 0, sx * 25f));
            }
        return g.gameObject;
    }

    /// <summary>
    /// Konağın içi: arka duvarda masa ve dedenin notu, ortada kürsü ve ahit defteri, çevresinde mumlar,
    /// yan duvarlarda raflar, portreler. Not ve defterin yerlerini (yerel) döndürür.
    /// </summary>
    public static void FurnishMansion(Transform t, HouseOptions o, out Vector3 notePos, out Vector3 ledgerPos)
    {
        float w = o.width, d = o.depth, plinth = 0.45f, k = WallThick, y = plinth + 0.05f;
        Table(t, new Vector3(0, y, -d / 2 + k + 0.55f), 0f, new Vector2(1.8f, 0.8f));
        Chair(t, new Vector3(0, y, -d / 2 + k + 1.35f), 180f);
        notePos = new Vector3(0.2f, y + 0.8f, -d / 2 + k + 0.55f);
        Box(t, notePos, new Vector3(0.24f, 0.01f, 0.32f), M.paper, new Vector3(0, -8f, 0));
        Cyl(t, new Vector3(-0.6f, y + 0.85f, -d / 2 + k + 0.5f), 0.08f, 0.14f, M.candle);

        // Kürsü ve defter
        var lect = Group(t, "Kürsü", new Vector3(0, y, 0.2f));
        Box(lect, new Vector3(0, 0.05f, 0), new Vector3(0.6f, 0.1f, 0.6f), M.darkWood);
        Box(lect, new Vector3(0, 0.55f, 0), new Vector3(0.14f, 1.0f, 0.14f), M.darkWood);
        Box(lect, new Vector3(0, 1.08f, 0), new Vector3(0.6f, 0.05f, 0.45f), M.darkWood, new Vector3(20f, 0, 0));
        ledgerPos = new Vector3(0, y + 1.16f, 0.2f);
        Box(t, ledgerPos, new Vector3(0.4f, 0.07f, 0.3f), M.barnRed, new Vector3(20f, 0, 0));
        for (int i = 0; i < 7; i++)
        {
            float a = i / 7f * Mathf.PI * 2f;
            Cyl(t, new Vector3(Mathf.Cos(a) * 1.3f, y + 0.08f, 0.2f + Mathf.Sin(a) * 1.3f), 0.07f, 0.16f, M.candle);
        }
        Rug(t, new Vector3(0, y, 0.2f), 0f, new Vector2(3.2f, 3.2f));

        // Yan duvarlarda raflar, arka duvarda portreler, devrilmiş sandalyeler
        foreach (var z in new[] { -2.5f, -1f, 1.5f })
        {
            Shelf(t, new Vector3(-w / 2 + k + 0.12f, y, z), 90f);
            Shelf(t, new Vector3(w / 2 - k - 0.12f, y, z), -90f);
        }
        foreach (var x in new[] { -3.2f, -1.8f, 1.8f, 3.2f })
        {
            Box(t, new Vector3(x, plinth + 2.4f, -d / 2 + k + 0.03f), new Vector3(0.8f, 1.0f, 0.05f), M.darkWood);
            Box(t, new Vector3(x, plinth + 2.4f, -d / 2 + k + 0.06f), new Vector3(0.62f, 0.82f, 0.01f), M.ash);
            Ball(t, new Vector3(x, plinth + 2.5f, -d / 2 + k + 0.07f), new Vector3(0.22f, 0.28f, 0.01f), M.monsterSkin);
        }
        Chair(t, new Vector3(-2.5f, y, 2f), R(0, 360), true);
        Chair(t, new Vector3(2.8f, y, 1.2f), R(0, 360), true);
    }
}
