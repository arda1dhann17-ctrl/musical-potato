using UnityEngine;
using static Shapes;

public static partial class PropFactory
{
    // ================= DOĞA =================

    public static void PineTree(Transform parent, Vector3 pos, float scale)
    {
        var t = Group(parent, "Çam", pos, R(0, 360));
        t.localScale = Vector3.one * scale;
        Cyl(t, new Vector3(0, 1.5f, 0), 0.4f, 3f, M.bark, default, true);
        float y = 1.6f;
        float size = 3.4f;
        for (int i = 0; i < 4; i++)
        {
            MeshGen.Place(t, MeshGen.Cone(), new Vector3(R(-0.1f, 0.1f), y, R(-0.1f, 0.1f)), new Vector3(size, size * 0.9f, size), new Vector3(0, R(0, 360), 0), M.pine);
            y += size * 0.45f;
            size *= 0.74f;
        }
    }

    public static void DeadTree(Transform parent, Vector3 pos, float scale)
    {
        var t = Group(parent, "Kuru Ağaç", pos, R(0, 360));
        t.localScale = Vector3.one * scale;
        Cyl(t, new Vector3(0, 2f, 0), 0.45f, 4f, M.deadWood, new Vector3(R(-4, 4), 0, R(-4, 4)), true);
        for (int i = 0; i < 6; i++)
        {
            float y = R(2.2f, 4f);
            float a = R(0, 360);
            float len = R(1.2f, 2.4f);
            var b = Group(t, "Dal", new Vector3(0, y, 0), a);
            Cyl(b, new Vector3(0, len * 0.4f, len * 0.3f), 0.12f, len, M.deadWood, new Vector3(R(35, 65), 0, 0));
            Cyl(b, new Vector3(0.2f, len * 0.75f, len * 0.5f), 0.06f, len * 0.5f, M.deadWood, new Vector3(R(10, 40), R(-40, 40), 0));
        }
    }

    public static void LeafTree(Transform parent, Vector3 pos, float scale)
    {
        var t = Group(parent, "Ağaç", pos, R(0, 360));
        t.localScale = Vector3.one * scale;
        Cyl(t, new Vector3(0, 1.6f, 0), 0.45f, 3.2f, M.bark, default, true);
        for (int i = 0; i < 5; i++)
            Ball(t, new Vector3(R(-1f, 1f), R(3.4f, 4.6f), R(-1f, 1f)), Vector3.one * R(1.8f, 2.6f), M.leaves);
    }

    public static void Rock(Transform parent, Vector3 pos, float scale)
    {
        var go = MeshGen.Place(parent, MeshGen.Rock(Random.Range(0, 5)), pos + Vector3.down * 0.15f * scale,
            new Vector3(scale * R(0.8f, 1.3f), scale, scale * R(0.8f, 1.3f)), new Vector3(0, R(0, 360), 0), Chance(0.3f) ? M.moss : M.stone, true, "Kaya");
    }

    public static void Bush(Transform parent, Vector3 pos)
    {
        var t = Group(parent, "Çalı", pos);
        for (int i = 0; i < 4; i++)
            Ball(t, new Vector3(R(-0.5f, 0.5f), R(0.3f, 0.6f), R(-0.5f, 0.5f)), Vector3.one * R(0.7f, 1.1f), M.leaves);
    }

    public static void Stump(Transform parent, Vector3 pos, bool axe)
    {
        var t = Group(parent, "Kütük", pos, R(0, 360));
        Cyl(t, new Vector3(0, 0.25f, 0), 0.7f, 0.5f, M.bark, default, true);
        Cyl(t, new Vector3(0, 0.505f, 0), 0.62f, 0.01f, M.wood);
        if (axe)
        {
            var a = Group(t, "Balta", new Vector3(0.05f, 0.55f, 0));
            a.localRotation = Quaternion.Euler(0, 0, -25);
            Box(a, new Vector3(0, 0.02f, 0), new Vector3(0.06f, 0.18f, 0.22f), M.metal);
            Cyl(a, new Vector3(0, 0.45f, 0), 0.05f, 0.8f, M.wood);
        }
    }

    public static void FallenLog(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Devrik Kütük", pos, rotY);
        Cyl(t, new Vector3(0, 0.3f, 0), 0.6f, R(3f, 5f), M.bark, new Vector3(90, 0, R(-5, 5)), true);
        Ball(t, new Vector3(0.1f, 0.55f, 0.6f), new Vector3(0.5f, 0.2f, 0.6f), M.moss);
    }

    // ================= ÇİFTLİK =================

    public static void Scarecrow(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Korkuluk", pos, rotY);
        Cyl(t, new Vector3(0, 1.2f, 0), 0.1f, 2.4f, M.wood, default, true);
        Cyl(t, new Vector3(0, 1.75f, 0), 0.08f, 1.8f, M.wood, new Vector3(0, 0, 90));
        // Gövde: yırtık palto
        Box(t, new Vector3(0, 1.45f, 0), new Vector3(0.6f, 0.75f, 0.28f), M.cloth);
        for (int s = -1; s <= 1; s += 2)
        {
            Box(t, new Vector3(s * 0.55f, 1.72f, 0), new Vector3(0.6f, 0.22f, 0.24f), M.cloth);
            for (int k = 0; k < 3; k++) Box(t, new Vector3(s * (0.85f + k * 0.03f), 1.62f - k * 0.04f, 0), new Vector3(0.03f, 0.18f, 0.03f), M.hay, new Vector3(0, 0, s * (10 + k * 12)));
        }
        for (int i = 0; i < 4; i++)
        {
            var strip = Group(t, "Paçavra", new Vector3(-0.22f + i * 0.15f, 1.1f, 0.12f));
            Box(strip, new Vector3(0, -0.2f, 0), new Vector3(0.1f, 0.4f, 0.02f), M.cloth);
            strip.gameObject.AddComponent<Sway>().angle = 12f;
        }
        // Çuval kafa, dikişli gözler, şapka
        Ball(t, new Vector3(0, 2.15f, 0), new Vector3(0.42f, 0.48f, 0.4f), M.cloth);
        Cyl(t, new Vector3(0, 1.92f, 0), 0.22f, 0.06f, M.rope);
        for (int s = -1; s <= 1; s += 2)
        {
            Box(t, new Vector3(s * 0.09f, 2.2f, 0.19f), new Vector3(0.09f, 0.015f, 0.01f), M.monsterSocket, new Vector3(0, 0, 45));
            Box(t, new Vector3(s * 0.09f, 2.2f, 0.19f), new Vector3(0.09f, 0.015f, 0.01f), M.monsterSocket, new Vector3(0, 0, -45));
        }
        for (int i = 0; i < 5; i++) Box(t, new Vector3(-0.1f + i * 0.05f, 2.02f, 0.18f), new Vector3(0.01f, 0.05f, 0.01f), M.monsterSocket);
        Box(t, new Vector3(0, 2.03f, 0.18f), new Vector3(0.24f, 0.012f, 0.01f), M.monsterSocket);
        Cyl(t, new Vector3(0, 2.38f, 0), 0.75f, 0.03f, M.hay, new Vector3(R(-8, 8), 0, R(-8, 8)));
        Cyl(t, new Vector3(0, 2.5f, 0), 0.38f, 0.26f, M.hay);
        if (Chance(0.5f)) Ball(t, new Vector3(0.6f, 1.95f, 0), new Vector3(0.2f, 0.12f, 0.12f), M.monsterSocket); // üstünde karga
    }

    public static void HayBale(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Saman Balyası", pos, rotY);
        Cyl(t, new Vector3(0, 0.6f, 0), 1.2f, 1.3f, M.hay, new Vector3(0, 0, 90), true);
        foreach (var x in new[] { -0.35f, 0.35f }) Cyl(t, new Vector3(x, 0.6f, 0), 1.23f, 0.05f, M.rope, new Vector3(0, 0, 90));
    }

    public static void HayStack(Transform parent, Vector3 pos)
    {
        var t = Group(parent, "Saman Yığını", pos);
        Cyl(t, new Vector3(0, 0.8f, 0), 2.4f, 1.6f, M.hay, default, true);
        Ball(t, new Vector3(0, 1.6f, 0), new Vector3(2.4f, 1.8f, 2.4f), M.hay);
        Cyl(t, new Vector3(0, 2.4f, 0), 0.08f, 1.2f, M.wood);
        var fork = Group(t, "Dirgen", new Vector3(1.2f, 0.9f, 0.3f));
        fork.localRotation = Quaternion.Euler(0, 0, 25);
        Cyl(fork, Vector3.zero, 0.05f, 1.8f, M.wood);
        for (int i = -1; i <= 1; i++) Box(fork, new Vector3(i * 0.06f, 1.0f, 0), new Vector3(0.02f, 0.3f, 0.02f), M.metal);
    }

    public static void Field(Transform parent, Vector3 center, float rotY, float w, float d)
    {
        var t = Group(parent, "Tarla", center, rotY);
        int rows = Mathf.FloorToInt(w / 1.2f);
        for (int i = 0; i < rows; i++)
        {
            float x = -w / 2 + i * 1.2f + 0.6f;
            Box(t, new Vector3(x, 0.08f, 0), new Vector3(0.6f, 0.25f, d), M.soil);
            for (float z = -d / 2 + 0.5f; z < d / 2; z += R(0.7f, 1.6f))
                if (Chance(0.6f)) Cyl(t, new Vector3(x + R(-0.1f, 0.1f), 0.5f, z), 0.04f, R(0.5f, 1.1f), Chance(0.5f) ? M.hay : M.deadWood, new Vector3(R(-15, 15), 0, R(-15, 15)));
        }
    }

    public static void WoodFence(Transform parent, Vector3 a, Vector3 b, float brokenChance = 0.12f)
    {
        var dir = b - a;
        float len = dir.magnitude;
        var t = Group(parent, "Çit", a, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        int posts = Mathf.Max(2, Mathf.RoundToInt(len / 2f) + 1);
        for (int i = 0; i < posts; i++)
        {
            float z = i * len / (posts - 1);
            Box(t, new Vector3(0, 0.6f, z), new Vector3(0.14f, 1.2f, 0.14f), M.timber, new Vector3(R(-4, 4), 0, R(-4, 4)), true);
            if (i == posts - 1) break;
            float segLen = len / (posts - 1);
            foreach (var y in new[] { 0.45f, 0.95f })
            {
                if (Chance(brokenChance))
                    Box(t, new Vector3(0.15f, 0.08f, z + segLen * 0.4f), new Vector3(0.05f, 0.12f, segLen * 0.8f), M.wood, new Vector3(0, R(-25, 25), 0));
                else
                    Box(t, new Vector3(0.04f, y, z + segLen / 2), new Vector3(0.05f, 0.12f, segLen + 0.1f), M.wood);
            }
        }
    }

    public static void Cart(Transform parent, Vector3 pos, float rotY, bool broken)
    {
        var t = Group(parent, broken ? "Kırık Araba" : "Araba", pos, rotY);
        var bed = Group(t, "Kasa", new Vector3(0, broken ? 0.55f : 0.85f, 0));
        if (broken) bed.localRotation = Quaternion.Euler(0, 0, 14);
        Box(bed, Vector3.zero, new Vector3(1.6f, 0.12f, 2.8f), M.wood, default, true);
        foreach (var s in new[] { -1f, 1f })
        {
            Box(bed, new Vector3(s * 0.78f, 0.25f, 0), new Vector3(0.06f, 0.45f, 2.8f), M.darkWood);
            Box(bed, new Vector3(0, 0.25f, s * 1.38f), new Vector3(1.6f, 0.45f, 0.06f), M.darkWood);
        }
        Box(bed, new Vector3(0.35f, -0.08f, 2.4f), new Vector3(0.08f, 0.08f, 2.2f), M.wood, new Vector3(-8, 0, 0));
        Box(bed, new Vector3(-0.35f, -0.08f, 2.4f), new Vector3(0.08f, 0.08f, 2.2f), M.wood, new Vector3(-8, 0, 0));
        Sack(bed, new Vector3(0.3f, 0.06f, -0.6f));
        for (int s = -1; s <= 1; s += 2)
        {
            if (broken && s > 0)
            {
                Wheel(t, new Vector3(1.6f, 0.06f, -0.8f), Vector3.zero); // yerde yatan teker
                continue;
            }
            Wheel(t, new Vector3(s * 0.95f, 0.55f, 0), new Vector3(0, 0, 90));
        }
    }

    static void Wheel(Transform parent, Vector3 pos, Vector3 euler)
    {
        var w = Group(parent, "Teker", pos);
        w.localRotation = Quaternion.Euler(euler);
        Cyl(w, Vector3.zero, 1.1f, 0.1f, M.darkWood);
        Cyl(w, Vector3.zero, 1.14f, 0.06f, M.metal);
        Cyl(w, Vector3.zero, 0.2f, 0.2f, M.metal);
        for (int i = 0; i < 4; i++) Box(w, Vector3.zero, new Vector3(1.0f, 0.05f, 0.05f), M.wood, new Vector3(0, i * 45f, 0));
    }

    public static Transform Barn(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Ahır", pos, rotY);
        float w = 9f, d = 12f, h = 4.5f;
        Box(t, new Vector3(0, 0.2f, 0), new Vector3(w + 0.3f, 0.4f, d + 0.3f), M.stone, default, true);
        Box(t, new Vector3(0, 0.4f + h / 2, 0), new Vector3(w, h, d), M.barnRed, default, true);
        for (int i = 0; i < 9; i++) Box(t, new Vector3(-w / 2 + 0.5f + i * 1.0f, 0.4f + h / 2, d / 2 + 0.02f), new Vector3(0.08f, h, 0.04f), M.darkWood);
        for (int i = 0; i < 12; i++) foreach (var s in new[] { -1f, 1f }) Box(t, new Vector3(s * (w / 2 + 0.02f), 0.4f + h / 2, -d / 2 + 0.5f + i), new Vector3(0.04f, h, 0.08f), M.darkWood);
        var roof = MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, 0.4f + h, 0), new Vector3(w + 1f, 3.6f, d + 1f), Vector3.zero, M.roof);
        // Büyük kapılar (biri aralık) ve samanlık kapağı
        Box(t, new Vector3(-1.1f, 2.0f, d / 2 + 0.08f), new Vector3(2.2f, 3.2f, 0.1f), M.barnRed);
        var door = Group(t, "Aralık Kapı", new Vector3(2.2f, 0, d / 2 + 0.08f), 35f);
        Box(door, new Vector3(-1.1f, 2.0f, 0), new Vector3(2.2f, 3.2f, 0.1f), M.barnRed);
        Box(door, new Vector3(-1.1f, 2.0f, 0.06f), new Vector3(2.6f, 0.12f, 0.04f), M.wood, new Vector3(0, 0, 50));
        Box(t, new Vector3(-1.1f, 2.0f, d / 2 + 0.14f), new Vector3(2.6f, 0.12f, 0.04f), M.wood, new Vector3(0, 0, 50));
        Box(t, new Vector3(0, 5.6f, d / 2 + 0.06f), new Vector3(1.6f, 1.3f, 0.06f), M.darkWood);
        Box(t, new Vector3(0, 6.6f, d / 2 + 0.6f), new Vector3(0.14f, 0.14f, 1.2f), M.timber);
        Cyl(t, new Vector3(0, 6.0f, d / 2 + 1.1f), 0.02f, 1.2f, M.rope);
        HayBale(t, new Vector3(-3.5f, 0, d / 2 + 2f), 20f);
        HayBale(t, new Vector3(-3.2f, 1.2f, d / 2 + 2f), 35f);
        Cart(t, new Vector3(4.5f, 0, d / 2 + 3f), -30f, false);
        return t;
    }

    // ================= ORMAN KULÜBESİ =================

    public static Transform Cabin(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Avcı Kulübesi", pos, rotY);
        float w = 6f, d = 5f, h = 2.8f;
        Box(t, new Vector3(0, h / 2 + 0.2f, 0), new Vector3(w - 0.2f, h, d - 0.2f), M.darkWood, default, true);
        int logs = 9;
        for (int i = 0; i < logs; i++)
        {
            float y = 0.2f + i * h / logs + 0.15f;
            bool alt = i % 2 == 0;
            Cyl(t, new Vector3(0, y, d / 2), 0.34f, w + (alt ? 0.6f : 0.3f), M.bark, new Vector3(0, 0, 90));
            Cyl(t, new Vector3(0, y, -d / 2), 0.34f, w + (alt ? 0.6f : 0.3f), M.bark, new Vector3(0, 0, 90));
            Cyl(t, new Vector3(w / 2, y + 0.15f, 0), 0.34f, d + (alt ? 0.3f : 0.6f), M.bark, new Vector3(90, 0, 0));
            Cyl(t, new Vector3(-w / 2, y + 0.15f, 0), 0.34f, d + (alt ? 0.3f : 0.6f), M.bark, new Vector3(90, 0, 0));
        }
        var roofGo = MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, h + 0.3f, 0), new Vector3(d + 1.2f, 1.8f, w + 1.4f), new Vector3(0, 90, 0), M.roof);
        Box(t, new Vector3(-w * 0.3f, h + 1.3f, -d * 0.1f), new Vector3(0.7f, 2.4f, 0.7f), M.stone);
        // Veranda ve kapı
        Box(t, new Vector3(0, 0.15f, d / 2 + 1f), new Vector3(w, 0.15f, 1.8f), M.wood, default, true);
        foreach (var s in new[] { -1f, 1f }) Cyl(t, new Vector3(s * (w / 2 - 0.3f), 1.5f, d / 2 + 1.8f), 0.18f, 2.8f, M.bark);
        Box(t, new Vector3(0, 2.95f, d / 2 + 1f), new Vector3(w + 0.4f, 0.1f, 2.2f), M.roof, new Vector3(-10, 0, 0));
        Box(t, new Vector3(0.8f, 1.2f, d / 2 + 0.2f), new Vector3(1.0f, 2.0f, 0.08f), M.timber);
        Box(t, new Vector3(-1.4f, 1.6f, d / 2 + 0.2f), new Vector3(0.8f, 0.7f, 0.06f), M.glass);
        // Kapının üstünde boynuzlar
        for (int s = -1; s <= 1; s += 2)
        {
            Cyl(t, new Vector3(0.8f + s * 0.2f, 2.5f, d / 2 + 0.3f), 0.05f, 0.5f, M.deadWood, new Vector3(0, 0, s * -40));
            Cyl(t, new Vector3(0.8f + s * 0.38f, 2.75f, d / 2 + 0.3f), 0.04f, 0.3f, M.deadWood, new Vector3(0, 0, s * -10));
        }
        Stump(t, new Vector3(2.8f, 0, d / 2 + 3f), true);
        WoodPile(t, new Vector3(-w / 2 - 0.9f, 0, 0), 90f);
        HangingLantern(t, new Vector3(-2.4f, 2.4f, d / 2 + 1.7f), false);
        return t;
    }

    // ================= KÖY EŞYALARI =================

    public static void Bench(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Bank", pos, rotY);
        Box(t, new Vector3(0, 0.45f, 0), new Vector3(1.8f, 0.08f, 0.45f), M.wood, default, true);
        Box(t, new Vector3(0, 0.8f, -0.2f), new Vector3(1.8f, 0.35f, 0.06f), M.wood, new Vector3(-10, 0, 0));
        foreach (var s in new[] { -1f, 1f }) Box(t, new Vector3(s * 0.75f, 0.22f, 0), new Vector3(0.08f, 0.45f, 0.4f), M.timber);
    }

    public static void NoticeBoard(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "İlan Tahtası", pos, rotY);
        foreach (var s in new[] { -1f, 1f }) Box(t, new Vector3(s * 0.9f, 1.1f, 0), new Vector3(0.14f, 2.2f, 0.14f), M.timber, default, true);
        Box(t, new Vector3(0, 1.45f, 0), new Vector3(1.8f, 1.1f, 0.08f), M.darkWood);
        MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, 2.15f, 0), new Vector3(0.6f, 0.35f, 2.2f), new Vector3(0, 90, 0), M.roof);
        // Başlık ve ilanlar (fotoğraflı kayıp ilanları + muhtarın duyurusu)
        const float face = 0.042f;
        SignQuad(t, new Vector3(0, 1.86f, face), new Vector3(0, 180, 0), new Vector2(1.6f, 0.22f), "ilan_baslik");
        string[] posters = { "ilan_ayse", "ilan_mehmet", "ilan_elif", "ilan_bilinmeyen" };
        float[] px = { -0.67f, -0.36f, -0.05f, 0.27f };
        for (int i = 0; i < posters.Length; i++)
        {
            float tilt = i == 3 ? R(7f, 11f) : R(-4f, 4f);
            SignQuad(t, new Vector3(px[i], 1.4f + R(-0.04f, 0.04f), face + 0.002f + i * 0.001f), new Vector3(0, 180, tilt),
                     new Vector2(0.27f, 0.36f), posters[i]);
        }
        SignQuad(t, new Vector3(0.66f, 1.52f, face + 0.002f), new Vector3(0, 180, R(-5f, 5f)), new Vector2(0.27f, 0.205f), "ilan_duyuru");
        // Yırtık eski kâğıt parçaları
        Box(t, new Vector3(0.64f, 1.15f, face), new Vector3(0.18f, 0.22f, 0.004f), M.paper, new Vector3(0, 0, R(-15, 15)));
        Box(t, new Vector3(-0.2f, 1.06f, face), new Vector3(0.12f, 0.08f, 0.004f), M.paper, new Vector3(0, 0, R(-20, 20)));
    }

    public static void SignPost(Transform parent, Vector3 pos, float rotY, string[] lines, float[] angles)
    {
        var t = Group(parent, "Yön Tabelası", pos, rotY);
        Box(t, new Vector3(0, 1.3f, 0), new Vector3(0.14f, 2.6f, 0.14f), M.timber, new Vector3(0, 0, R(-4, 4)), true);
        for (int i = 0; i < lines.Length; i++)
        {
            var arm = Group(t, "Ok", new Vector3(0, 2.2f - i * 0.4f, 0), angles[i]);
            Box(arm, new Vector3(0, 0, 0.7f), new Vector3(0.04f, 0.3f, 1.3f), M.wood);
            string slug = Slug(lines[i]);
            // İki yüz: her biri kendi tarafından okunur, ok ucu dışarıyı gösterir.
            SignQuad(arm, new Vector3(0.022f, 0, 0.7f), new Vector3(0, -90, 0), new Vector2(1.3f, 0.3f), "ok_" + slug + "_sag");
            SignQuad(arm, new Vector3(-0.022f, 0, 0.7f), new Vector3(0, 90, 0), new Vector2(1.3f, 0.3f), "ok_" + slug + "_sol");
        }
    }

    /// <summary>Rüzgârda sallanan beyaz çarşaflı çamaşır ipi.</summary>
    public static void LaundryLine(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Çamaşır İpi", pos, rotY);
        foreach (var s in new[] { -1f, 1f }) Box(t, new Vector3(s * 2.5f, 1.1f, 0), new Vector3(0.1f, 2.2f, 0.1f), M.timber, default, true);
        Cyl(t, new Vector3(0, 2.05f, 0), 0.02f, 5f, M.rope, new Vector3(0, 0, 90));
        for (int i = 0; i < 3; i++)
        {
            var sheet = Group(t, "Çarşaf", new Vector3(-1.6f + i * 1.6f, 2.05f, 0));
            Box(sheet, new Vector3(0, -0.6f, 0), new Vector3(1.2f, 1.2f, 0.02f), Chance(0.7f) ? M.clothWhite : M.cloth);
            var sw = sheet.gameObject.AddComponent<Sway>();
            sw.axis = Vector3.right;
            sw.angle = 14f;
            sw.speed = 1.6f;
        }
    }

}
