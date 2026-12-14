using UnityEngine;
using static Shapes;

/// <summary>Aşama 5: ev olaylarının eşyaları (ayna, radyo, çizimler, ambar kapağı, saman deliği, beşik, ocak) ve köylüler.</summary>
public static partial class PropFactory
{
    /// <summary>Bir olay noktası: etkileşim için tetikleyici kutu ve EventSpot bileşeni.</summary>
    public static EventSpot Spot(Transform parent, string name, Vector3 localPos, Vector3 size, string key, string labelTr, string labelEn)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        var col = g.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = size;
        var s = g.AddComponent<EventSpot>();
        s.key = key;
        s.labelTr = labelTr;
        s.labelEn = labelEn;
        return s;
    }

    /// <summary>Duvara asılı ayna. pos: duvar yüzeyi (yerel), ayna +Z'ye bakar. Aynadaki karanlık siluet geri döner.</summary>
    public static GameObject Mirror(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Ayna", pos, rotY);
        Box(g, new Vector3(0, 0, 0.02f), new Vector3(0.75f, 1.2f, 0.04f), M.darkWood);
        Box(g, new Vector3(0, 0, 0.045f), new Vector3(0.62f, 1.06f, 0.01f), M.glass);
        // Çatlak
        Box(g, new Vector3(0.1f, 0.2f, 0.052f), new Vector3(0.01f, 0.5f, 0.002f), M.clothWhite, new Vector3(0, 0, 25f));
        // Aynadaki siluet: uzun saçlı bir kız, omzunun hemen arkasında
        var fig = Group(g, "Aynadaki", new Vector3(0.12f, -0.1f, 0.052f));
        Ball(fig, new Vector3(0, 0.22f, 0), new Vector3(0.14f, 0.18f, 0.004f), M.monsterSkin);
        Box(fig, new Vector3(0, 0.15f, -0.001f), new Vector3(0.2f, 0.34f, 0.003f), M.monsterCloth);
        Box(fig, new Vector3(0, -0.2f, 0), new Vector3(0.24f, 0.5f, 0.004f), M.monsterCloth);
        foreach (var sx in new[] { -0.03f, 0.03f }) Ball(fig, new Vector3(sx, 0.24f, 0.002f), new Vector3(0.02f, 0.012f, 0.002f), M.monsterEye);
        return fig.gameObject;
    }

    /// <summary>Masa üstü eski lambalı radyo.</summary>
    public static void Radio(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Radyo", pos, rotY);
        Box(g, new Vector3(0, 0.15f, 0), new Vector3(0.5f, 0.3f, 0.25f), M.darkWood);
        Box(g, new Vector3(-0.08f, 0.16f, 0.126f), new Vector3(0.26f, 0.2f, 0.01f), M.cloth);
        Box(g, new Vector3(0.16f, 0.2f, 0.126f), new Vector3(0.12f, 0.05f, 0.01f), M.candle);
        foreach (var x in new[] { 0.12f, 0.2f }) Cyl(g, new Vector3(x, 0.09f, 0.13f), 0.05f, 0.03f, M.metal, new Vector3(90, 0, 0));
        Cyl(g, new Vector3(-0.2f, 0.45f, -0.05f), 0.01f, 0.35f, M.metal, new Vector3(0, 0, 20f));
        PointLight(g, new Vector3(0.16f, 0.25f, 0.2f), new Color(1f, 0.7f, 0.3f), 1.2f, 0.4f);
    }

    /// <summary>Duvardaki kayıp ilanları (kâğıtlar). pos: duvar yüzeyi, +Z'ye bakar.</summary>
    public static void MissingPosters(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Kayıp İlanları", pos, rotY);
        for (int i = 0; i < 4; i++)
        {
            var p = new Vector3(-0.5f + i * 0.34f, R(-0.08f, 0.08f), 0.01f);
            Box(g, p, new Vector3(0.28f, 0.36f, 0.005f), M.paper, new Vector3(0, 0, R(-6f, 6f)));
            Box(g, p + new Vector3(0, 0.05f, 0.004f), new Vector3(0.14f, 0.14f, 0.003f), M.darkWood);
            Box(g, p + new Vector3(0, -0.11f, 0.004f), new Vector3(0.2f, 0.02f, 0.003f), M.ash);
        }
    }

    /// <summary>Duvara kömürle çizilmiş çocuk resimleri. pos: duvar yüzeyi, +Z'ye bakar.</summary>
    public static void WallDrawings(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Duvar Çizimleri", pos, rotY);
        // Değirmen: gövde ve dört kanat
        Box(g, new Vector3(0, 0, 0.005f), new Vector3(0.04f, 0.5f, 0.002f), M.ash);
        for (int i = 0; i < 4; i++)
            Box(g, new Vector3(0, 0.25f, 0.006f), new Vector3(0.02f, 0.5f, 0.002f), M.ash, new Vector3(0, 0, 20f + i * 90f));
        // Altında küçük bir figür
        Ball(g, new Vector3(0, -0.3f, 0.006f), new Vector3(0.06f, 0.06f, 0.002f), M.ash);
        Box(g, new Vector3(0, -0.4f, 0.006f), new Vector3(0.05f, 0.12f, 0.002f), M.ash);
        // Etrafında uzun kollu gölgeler
        foreach (var x in new[] { -0.55f, 0.5f, -0.35f })
        {
            Box(g, new Vector3(x, 0.05f, 0.005f), new Vector3(0.07f, 0.55f, 0.002f), M.ash);
            Box(g, new Vector3(x + 0.12f, 0.1f, 0.005f), new Vector3(0.02f, 0.4f, 0.002f), M.ash, new Vector3(0, 0, -35f));
        }
        Box(g, new Vector3(0.75f, -0.1f, 0.005f), new Vector3(0.3f, 0.3f, 0.002f), M.barnRed, new Vector3(0, 0, 12f));
    }

    /// <summary>Yerde paslı ahşap ambar kapağı (değirmenin un ambarı).</summary>
    public static void Trapdoor(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Ambar Kapağı", pos, rotY);
        Box(g, new Vector3(0, 0.04f, 0), new Vector3(1.4f, 0.1f, 1.2f), M.stone);
        for (int i = 0; i < 5; i++)
            Box(g, new Vector3(-0.48f + i * 0.24f, 0.1f, 0), new Vector3(0.22f, 0.05f, 1.0f), M.darkWood);
        foreach (var z in new[] { -0.3f, 0.3f }) Box(g, new Vector3(0, 0.13f, z), new Vector3(1.1f, 0.02f, 0.08f), M.rust);
        Cyl(g, new Vector3(0.35f, 0.15f, 0), 0.14f, 0.02f, M.rust);
    }

    /// <summary>Ahırın arkasında, altında delik olan alçak saman yığını.</summary>
    public static void HayHole(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Saman Deliği", pos, rotY);
        for (int i = 0; i < 6; i++)
            Ball(g, new Vector3(R(-0.7f, 0.7f), R(0.15f, 0.3f), R(-0.5f, 0.5f)), new Vector3(R(0.9f, 1.4f), R(0.4f, 0.6f), R(0.8f, 1.2f)), M.hay);
        Box(g, new Vector3(0.9f, 0.4f, 0), new Vector3(0.05f, 0.8f, 0.05f), M.wood, new Vector3(0, 0, 30f));
    }

    /// <summary>Sallanan tahta beşik.</summary>
    public static void Cradle(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Beşik", pos, rotY);
        foreach (var sz in new[] { -0.45f, 0.45f })
        {
            Box(g, new Vector3(0, 0.08f, sz), new Vector3(0.6f, 0.05f, 0.06f), M.darkWood, new Vector3(0, 0, 0));
            Box(g, new Vector3(0, 0.45f, sz), new Vector3(0.06f, 0.75f, 0.06f), M.darkWood);
        }
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(0.5f, 0.3f, 0.85f), M.wood);
        Box(g, new Vector3(0, 0.58f, 0), new Vector3(0.44f, 0.06f, 0.8f), M.clothWhite);
        Box(g, new Vector3(0, 0.83f, 0), new Vector3(0.04f, 0.04f, 0.95f), M.darkWood);
    }

    /// <summary>Kara sobalı eski ocak.</summary>
    public static void Stove(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Ocak", pos, rotY);
        Box(g, new Vector3(0, 0.4f, 0), new Vector3(0.7f, 0.8f, 0.6f), M.darkStone, default, true);
        Box(g, new Vector3(0, 0.35f, 0.301f), new Vector3(0.35f, 0.3f, 0.01f), M.ash);
        Cyl(g, new Vector3(0, 1.3f, -0.1f), 0.16f, 1.0f, M.rust);
        Cyl(g, new Vector3(0, 0.82f, 0.1f), 0.28f, 0.06f, M.metal);
    }

    /// <summary>Kurtarılan köylü: basit gövde, baş ve elinde fener. child: küçük boy.</summary>
    public static Transform Villager(Transform parent, string name, Vector3 pos, float rotY, bool child, Material clothes)
    {
        var g = Group(parent, name, pos, rotY);
        float sc = child ? 0.68f : 1f;
        var body = Group(g, "Gövde", Vector3.zero);
        body.localScale = Vector3.one * sc;
        Capsule(body, new Vector3(0, 0.95f, 0), new Vector3(0.5f, 0.62f, 0.34f), clothes, default, true);
        Box(body, new Vector3(0, 0.3f, 0), new Vector3(0.42f, 0.6f, 0.3f), M.darkWood);
        Ball(body, new Vector3(0, 1.72f, 0), new Vector3(0.26f, 0.3f, 0.27f), M.skin);
        Ball(body, new Vector3(0, 1.8f, -0.03f), new Vector3(0.3f, 0.22f, 0.3f), child ? M.darkWood : M.ash);
        foreach (var sx in new[] { -0.06f, 0.06f }) Ball(body, new Vector3(sx, 1.74f, 0.13f), new Vector3(0.03f, 0.03f, 0.02f), M.ash);
        Capsule(body, new Vector3(-0.3f, 1.05f, 0.05f), new Vector3(0.12f, 0.3f, 0.12f), clothes, new Vector3(-20f, 0, 8f));
        Capsule(body, new Vector3(0.3f, 1.0f, 0.15f), new Vector3(0.12f, 0.3f, 0.12f), clothes, new Vector3(-50f, 0, -8f));
        var lantern = Group(body, "Fener", new Vector3(0.34f, 0.72f, 0.35f));
        Box(lantern, Vector3.zero, new Vector3(0.14f, 0.2f, 0.14f), M.lanternLit);
        Box(lantern, new Vector3(0, 0.12f, 0), new Vector3(0.16f, 0.03f, 0.16f), M.metal);
        PointLight(g, new Vector3(0.34f * sc, 0.8f * sc, 0.4f * sc), new Color(1f, 0.7f, 0.35f), 4.5f, 0.9f);
        return g;
    }
}
