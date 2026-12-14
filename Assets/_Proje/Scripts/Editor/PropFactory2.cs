using UnityEngine;
using static Shapes;

public static partial class PropFactory
{
    // ================= FENER DİREĞİ =================

    public static void LampPostBroken(Transform t)
    {
        Box(t, new Vector3(0, 0.15f, 0), new Vector3(0.7f, 0.3f, 0.7f), M.stone, default, true);
        Cyl(t, new Vector3(0, 0.8f, 0), 0.16f, 1.1f, M.metal);
        Box(t, new Vector3(0.02f, 1.36f, 0), new Vector3(0.18f, 0.06f, 0.18f), M.rust, new Vector3(20, 0, 30)); // kırık uç
        var fallen = Group(t, "Devrik Üst", new Vector3(0.4f, 0.12f, 1.4f), 25f);
        Cyl(fallen, Vector3.zero, 0.14f, 2.4f, M.metal, new Vector3(90, 0, 0));
        Box(fallen, new Vector3(0, 0.05f, 1.3f), new Vector3(0.28f, 0.3f, 0.28f), M.rust, new Vector3(10, 30, 70));
        for (int i = 0; i < 7; i++) Box(t, new Vector3(R(-0.6f, 1.2f), 0.02f, R(1f, 3f)), new Vector3(R(0.05f, 0.14f), 0.01f, R(0.05f, 0.12f)), M.glass, new Vector3(0, R(0, 180), 0));
    }

    public static void LampPostFixed(Transform t, out Light light)
    {
        Box(t, new Vector3(0, 0.15f, 0), new Vector3(0.7f, 0.3f, 0.7f), M.stone, default, true);
        Cyl(t, new Vector3(0, 0.45f, 0), 0.3f, 0.3f, M.metal);
        Cyl(t, new Vector3(0, 1.9f, 0), 0.14f, 3.2f, M.metal);
        foreach (var y in new[] { 0.8f, 2.4f }) Cyl(t, new Vector3(0, y, 0), 0.2f, 0.06f, M.metal);
        Box(t, new Vector3(0, 3.45f, 0), new Vector3(0.36f, 0.08f, 0.36f), M.metal);
        Box(t, new Vector3(0, 3.75f, 0), new Vector3(0.32f, 0.5f, 0.32f), M.lanternLit);
        foreach (var a in new[] { -1f, 1f })
            foreach (var b in new[] { -1f, 1f })
                Box(t, new Vector3(a * 0.16f, 3.75f, b * 0.16f), new Vector3(0.03f, 0.52f, 0.03f), M.metal);
        MeshGen.Place(t, MeshGen.Pyramid(), new Vector3(0, 4.0f, 0), new Vector3(0.46f, 0.3f, 0.46f), Vector3.zero, M.metal);
        light = PointLight(t, new Vector3(0, 3.75f, 0), new Color(1f, 0.68f, 0.32f), 15f, 1.9f, true);
        light.gameObject.AddComponent<LightFlicker>().amount = 0.08f;
    }

    // ================= KUYU =================

    public static void WellBroken(Transform t)
    {
        StoneRing(t, 1.1f, 0.45f, 0.35f, true);
        Cyl(t, new Vector3(0, 0.3f, 0), 1.6f, 0.05f, M.water);
        Box(t, new Vector3(1.8f, 0.2f, 0.6f), new Vector3(0.12f, 0.12f, 2.2f), M.darkWood, new Vector3(0, 30, 80));
        Box(t, new Vector3(-1.6f, 0.15f, -0.9f), new Vector3(0.12f, 0.12f, 2.0f), M.darkWood, new Vector3(0, -20, 85));
        var bucket = Group(t, "Kova", new Vector3(1.4f, 0.2f, -1.2f));
        Cyl(bucket, Vector3.zero, 0.4f, 0.4f, M.wood, new Vector3(90, 30, 0));
        Cyl(bucket, Vector3.zero, 0.42f, 0.05f, M.metal, new Vector3(90, 30, 0));
        Cyl(t, new Vector3(-0.6f, 0.03f, 1.6f), 0.5f, 0.04f, M.rope); // kopmuş ip yumağı
    }

    public static void WellFixed(Transform t)
    {
        StoneRing(t, 1.1f, 0.85f, 0.35f, false);
        Cyl(t, new Vector3(0, 0.5f, 0), 1.6f, 0.05f, M.water);
        foreach (var s in new[] { -1f, 1f })
            Box(t, new Vector3(s * 1.0f, 1.4f, 0), new Vector3(0.18f, 2.8f, 0.18f), M.timber, default, true);
        Cyl(t, new Vector3(0, 2.1f, 0), 0.16f, 2.2f, M.wood, new Vector3(0, 0, 90)); // makara
        Box(t, new Vector3(1.25f, 2.1f, 0.15f), new Vector3(0.06f, 0.06f, 0.35f), M.metal); // kol
        Box(t, new Vector3(1.25f, 2.1f, 0.32f), new Vector3(0.05f, 0.25f, 0.05f), M.metal);
        Cyl(t, new Vector3(0, 1.45f, 0), 0.03f, 1.3f, M.rope);
        Cyl(t, new Vector3(0, 0.78f, 0), 0.32f, 0.32f, M.wood);
        Cyl(t, new Vector3(0, 0.88f, 0), 0.34f, 0.04f, M.metal);
        MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, 2.75f, 0), new Vector3(1.4f, 0.8f, 2.6f), new Vector3(0, 90, 0), M.roofRed);
        HangingLantern(t, new Vector3(-1.0f, 2.3f, 0.35f), true);
    }

    static void StoneRing(Transform t, float radius, float height, float thick, bool broken)
    {
        int n = 16;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            float h = broken ? height * R(0.3f, 1f) : height * (i % 2 == 0 ? 1f : 0.92f);
            var p = new Vector3(Mathf.Cos(a) * radius, h / 2, Mathf.Sin(a) * radius);
            Box(t, p, new Vector3(thick, h, radius * 0.42f), i % 3 == 0 ? M.darkStone : M.stone, new Vector3(0, -a * Mathf.Rad2Deg, 0), true);
            if (!broken) Box(t, new Vector3(p.x, h + 0.05f, p.z), new Vector3(thick + 0.06f, 0.1f, radius * 0.44f), M.stone, new Vector3(0, -a * Mathf.Rad2Deg, 0));
        }
        if (broken)
            for (int i = 0; i < 6; i++)
                Box(t, new Vector3(R(-2f, 2f), 0.12f, R(-2f, 2f)), new Vector3(0.35f, 0.25f, 0.45f), M.stone, new Vector3(R(0, 30), R(0, 180), R(0, 30)));
    }

    // ================= ŞAPEL =================

    /// <summary>Şapel binası (çan kulesi dahil, çan hariç). Ön yüz +Z.</summary>
    public static void Chapel(Transform t)
    {
        float w = 8f, d = 14f, h = 6f;
        Box(t, new Vector3(0, 0.3f, 0), new Vector3(w + 0.6f, 0.6f, d + 0.6f), M.darkStone, default, true);
        Box(t, new Vector3(0, 0.6f + h / 2, 0), new Vector3(w, h, d), M.stone, default, true, "Duvarlar");
        // Payandalar
        for (int i = 0; i < 4; i++)
            foreach (var s in new[] { -1f, 1f })
                Box(t, new Vector3(s * (w / 2 + 0.3f), 2f, -d / 2 + 2f + i * 3.3f), new Vector3(0.6f, 4f, 0.8f), M.darkStone, new Vector3(0, 0, 0));
        MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, 0.6f + h, 0), new Vector3(w + 1f, 4.2f, d + 1f), Vector3.zero, M.roof);
        // Uzun pencereler
        for (int i = 0; i < 4; i++)
            foreach (var s in new[] { -1f, 1f })
            {
                var g = Group(t, "Şapel Penceresi", new Vector3(s * (w / 2 + 0.02f), 3.4f, -d / 2 + 2f + i * 3.3f), s * 90f);
                Box(g, new Vector3(0, 0, 0.04f), new Vector3(0.9f, 2.4f, 0.08f), M.darkStone);
                Box(g, new Vector3(0, 0, 0.07f), new Vector3(0.65f, 2.1f, 0.04f), M.glass, default, false, "Cam");
                Cyl(g, new Vector3(0, 1.2f, 0.05f), 0.9f, 0.1f, M.darkStone, new Vector3(90, 0, 0));
            }
        // Ön cephe: kemerli kapı ve yuvarlak pencere
        float fz = d / 2 + 0.02f;
        Box(t, new Vector3(0, 1.85f, fz + 0.05f), new Vector3(2.2f, 2.5f, 0.1f), M.darkStone);
        Cyl(t, new Vector3(0, 3.1f, fz + 0.05f), 2.2f, 0.1f, M.darkStone, new Vector3(90, 0, 0));
        Box(t, new Vector3(0, 1.75f, fz + 0.1f), new Vector3(1.7f, 2.3f, 0.06f), M.darkWood);
        Cyl(t, new Vector3(0, 2.9f, fz + 0.1f), 1.7f, 0.06f, M.darkWood, new Vector3(90, 0, 0));
        Box(t, new Vector3(0, 1.75f, fz + 0.14f), new Vector3(0.04f, 2.3f, 0.03f), M.metal);
        foreach (var y in new[] { 1.2f, 2.4f }) Box(t, new Vector3(0, y, fz + 0.14f), new Vector3(1.6f, 0.06f, 0.03f), M.metal);
        Cyl(t, new Vector3(0, 5.2f, fz + 0.05f), 1.4f, 0.1f, M.darkStone, new Vector3(90, 0, 0));
        Cyl(t, new Vector3(0, 5.2f, fz + 0.08f), 1.1f, 0.06f, M.glass, new Vector3(90, 0, 0), false, "Gül Pencere");
        for (int i = 0; i < 3; i++) Box(t, new Vector3(0, 0.15f + i * 0.15f, fz + 1.6f - i * 0.35f), new Vector3(3f - i * 0.3f, 0.15f, 0.4f), M.stone, default, true);

        // Çan kulesi (arkada)
        var tower = Group(t, "Çan Kulesi", new Vector3(0, 0, -d / 2 - 1.2f));
        Box(tower, new Vector3(0, 4.5f, 0), new Vector3(3.4f, 9f, 3.4f), M.stone, default, true);
        foreach (var a in new[] { -1f, 1f })
            foreach (var b in new[] { -1f, 1f })
                Box(tower, new Vector3(a * 1.45f, 10.4f, b * 1.45f), new Vector3(0.5f, 2.8f, 0.5f), M.stone);
        Box(tower, new Vector3(0, 9.05f, 0), new Vector3(3.6f, 0.2f, 3.6f), M.darkStone);
        Box(tower, new Vector3(0, 11.85f, 0), new Vector3(3.7f, 0.25f, 3.7f), M.darkStone);
        MeshGen.Place(tower, MeshGen.Pyramid(), new Vector3(0, 11.95f, 0), new Vector3(3.9f, 4.5f, 3.9f), Vector3.zero, M.roof);
        Box(tower, new Vector3(0, 17.2f, 0), new Vector3(0.14f, 1.4f, 0.14f), M.metal);
        Box(tower, new Vector3(0, 17.4f, 0), new Vector3(0.8f, 0.14f, 0.14f), M.metal);
        Cyl(tower, new Vector3(0, 10.9f, 0), 0.1f, 1.8f, M.wood, new Vector3(0, 0, 90)); // çan kirişi
    }

    public static void BellBroken(Transform t)
    {
        var bell = Group(t, "Düşmüş Çan", new Vector3(3.3f, 0.5f, -d_tower + 0.5f), 30f);
        bell.localRotation = Quaternion.Euler(70, 30, 0);
        Bell(bell);
        Cyl(t, new Vector3(-1.5f, 0.05f, -d_tower), 0.8f, 0.06f, M.rope);
        Box(t, new Vector3(0.2f, 0.1f, -d_tower - 1.8f), new Vector3(0.12f, 0.12f, 1.9f), M.wood, new Vector3(0, 40, 0));
    }

    public static void BellFixed(Transform t)
    {
        var bell = Group(t, "Çan", new Vector3(0, 10.0f, -d_tower));
        Bell(bell);
        var swing = bell.gameObject.AddComponent<Sway>();
        swing.axis = Vector3.right;
        swing.angle = 10f;
        swing.speed = 1.2f;
        // Şapelin içi aydınlanır: vitraylar yanar, mumlar
        PointLight(t, new Vector3(0, 3.5f, 0), new Color(1f, 0.55f, 0.25f), 16f, 1.6f).gameObject.AddComponent<LightFlicker>();
        for (int i = 0; i < 6; i++)
            Cyl(t, new Vector3(-1.5f + i * 0.6f, 0.95f, 7.3f), 0.08f, 0.3f, M.candle);
        PointLight(t, new Vector3(0, 1.4f, 8.2f), new Color(1f, 0.6f, 0.3f), 9f, 1.2f).gameObject.AddComponent<LightFlicker>();
    }

    const float d_tower = 8.2f; // kulenin şapel merkezine göre z uzaklığı (d/2 + 1.2)

    static void Bell(Transform b)
    {
        Cyl(b, new Vector3(0, -0.2f, 0), 0.9f, 0.8f, M.gold);
        Cyl(b, new Vector3(0, -0.62f, 0), 1.25f, 0.12f, M.gold);
        Ball(b, new Vector3(0, 0.2f, 0), new Vector3(0.9f, 0.5f, 0.9f), M.gold);
        Ball(b, new Vector3(0, -0.6f, 0), Vector3.one * 0.25f, M.metal);
    }

    // ================= MEZARLIK =================

    public static void Tombstone(Transform parent, Vector3 pos, float rotY, int kind)
    {
        var t = Group(parent, "Mezar", pos, rotY);
        t.localRotation *= Quaternion.Euler(R(-8, 8), 0, R(-10, 10));
        var mat = Chance(0.3f) ? M.moss : M.tombstone;
        switch (kind % 4)
        {
            case 0: // yuvarlak başlı
                Box(t, new Vector3(0, 0.45f, 0), new Vector3(0.6f, 0.9f, 0.14f), mat, default, true);
                Cyl(t, new Vector3(0, 0.9f, 0), 0.6f, 0.14f, mat, new Vector3(90, 0, 0));
                break;
            case 1: // haç
                Box(t, new Vector3(0, 0.6f, 0), new Vector3(0.14f, 1.2f, 0.14f), mat, default, true);
                Box(t, new Vector3(0, 0.88f, 0), new Vector3(0.6f, 0.14f, 0.14f), mat);
                break;
            case 2: // dikilitaş
                Box(t, new Vector3(0, 0.15f, 0), new Vector3(0.6f, 0.3f, 0.6f), M.darkStone, default, true);
                Box(t, new Vector3(0, 0.85f, 0), new Vector3(0.3f, 1.1f, 0.3f), mat);
                MeshGen.Place(t, MeshGen.Pyramid(), new Vector3(0, 1.4f, 0), new Vector3(0.3f, 0.3f, 0.3f), Vector3.zero, mat);
                break;
            default: // yatık taş ve toprak
                Box(t, new Vector3(0, 0.1f, 0), new Vector3(0.9f, 0.2f, 1.8f), M.soil);
                Box(t, new Vector3(0, 0.35f, -0.85f), new Vector3(0.5f, 0.6f, 0.1f), mat);
                break;
        }
        if (Chance(0.25f)) Cyl(t, new Vector3(R(-0.3f, 0.3f), 0.05f, 0.4f), 0.1f, 0.1f, M.candle);
    }

    /// <summary>Kazılmış, boş bir mezar. Yanında toprak yığını ve kürek.</summary>
    public static void OpenGrave(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Açık Mezar", pos, rotY);
        Box(t, new Vector3(0, 0.01f, 0), new Vector3(1.0f, 0.02f, 2.0f), M.monsterSocket);
        Ball(t, new Vector3(1.1f, 0.1f, 0), new Vector3(1.1f, 0.6f, 2.0f), M.soil);
        var shovel = Group(t, "Kürek", new Vector3(1.0f, 0.6f, 0.9f));
        shovel.localRotation = Quaternion.Euler(20, 0, -15);
        Cyl(shovel, Vector3.zero, 0.05f, 1.3f, M.wood);
        Box(shovel, new Vector3(0, -0.72f, 0), new Vector3(0.25f, 0.3f, 0.03f), M.rust);
        Box(t, new Vector3(0, 0.4f, -1.1f), new Vector3(0.5f, 0.8f, 0.12f), M.tombstone, new Vector3(-15, 0, 8));
    }

    public static void IronFence(Transform parent, Vector3 a, Vector3 b)
    {
        var dir = b - a;
        float len = dir.magnitude;
        var t = Group(parent, "Demir Çit", a, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        int n = Mathf.Max(2, Mathf.RoundToInt(len / 0.25f));
        for (int i = 0; i <= n; i++)
        {
            if (Chance(0.06f)) continue;
            float z = i * len / n;
            float lean = Chance(0.1f) ? R(-15, 15) : 0f;
            Cyl(t, new Vector3(0, 0.75f, z), 0.04f, 1.5f, M.metal, new Vector3(lean, 0, 0));
            if (i % 8 == 0) Box(t, new Vector3(0, 0.8f, z), new Vector3(0.14f, 1.6f, 0.14f), M.metal);
        }
        Box(t, new Vector3(0, 0.3f, len / 2), new Vector3(0.04f, 0.05f, len), M.metal);
        Box(t, new Vector3(0, 1.3f, len / 2), new Vector3(0.04f, 0.05f, len), M.metal);
        var col = t.gameObject.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0.75f, len / 2);
        col.size = new Vector3(0.2f, 1.5f, len);
    }

    // ================= DEĞİRMEN =================

    public static void WindmillBase(Transform t)
    {
        float[] radii = { 3.4f, 3.2f, 3.0f, 2.8f, 2.6f, 2.4f };
        for (int i = 0; i < radii.Length; i++)
            Cyl(t, new Vector3(0, 0.75f + i * 1.5f, 0), radii[i] * 2f, 1.52f, i % 2 == 0 ? M.stone : M.plasterDirty, default, true);
        Box(t, new Vector3(0, 1.1f, 3.42f), new Vector3(1.3f, 2.2f, 0.3f), M.darkWood);
        for (int i = 0; i < 3; i++)
        {
            float a = i * 110f + 30f;
            var g = Group(t, "Pencere", Quaternion.Euler(0, a, 0) * new Vector3(0, 3.5f + i * 1.8f, 3.05f - i * 0.2f), a);
            Box(g, Vector3.zero, new Vector3(0.6f, 0.8f, 0.15f), M.glass);
            Box(g, new Vector3(0, -0.45f, 0.05f), new Vector3(0.75f, 0.08f, 0.2f), M.timber);
        }
        // Başlık (dönmeyen kısım)
        MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, 9.0f, 0), new Vector3(5.4f, 2.2f, 5.4f), Vector3.zero, M.thatch);
        Box(t, new Vector3(0, 9.3f, 3.0f), new Vector3(1.0f, 1.0f, 2.4f), M.darkWood);
    }

    public static Transform WindmillSails(Transform parent, bool mounted)
    {
        var hub = Group(parent, "Kanatlar", mounted ? new Vector3(0, 9.3f, 4.3f) : new Vector3(3f, 0.3f, 6f));
        if (!mounted) hub.localRotation = Quaternion.Euler(80, 25, 0);
        Cyl(hub, Vector3.zero, 0.6f, 0.5f, M.darkWood, new Vector3(90, 0, 0));
        for (int i = 0; i < 4; i++)
        {
            if (!mounted && i == 2) continue; // biri kırık, kayıp
            var arm = Group(hub, "Kanat", Vector3.zero);
            arm.localRotation = Quaternion.Euler(0, 0, i * 90f + 10f);
            Box(arm, new Vector3(0, 3.6f, 0.1f), new Vector3(0.22f, 7.2f, 0.18f), M.darkWood);
            for (int k = 0; k < 8; k++) Box(arm, new Vector3(0.5f, 1.2f + k * 0.8f, 0.12f), new Vector3(1.1f, 0.06f, 0.06f), M.wood);
            Box(arm, new Vector3(0.95f, 4.0f, 0.1f), new Vector3(0.06f, 6.0f, 0.06f), M.wood);
            if (mounted || Chance(0.5f)) Box(arm, new Vector3(0.5f, 4.0f, 0.16f), new Vector3(0.95f, 5.8f, 0.02f), M.clothWhite);
        }
        if (mounted)
        {
            var sp = hub.gameObject.AddComponent<Spinner>();
            sp.axis = Vector3.forward;
            sp.speed = 18f;
        }
        return hub;
    }
}
