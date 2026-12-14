using System.Collections.Generic;
using UnityEngine;
using static Shapes;

/// <summary>Girilebilen evler: içi boş duvarlar, açılan kapılar, odalar ve eşyalar.</summary>
public static partial class PropFactory
{
    public const float WallThick = 0.2f;
    public const float DoorWidth = 1.2f, DoorHeight = 2.2f;

    /// <summary>Bir evin içine konacak kabın yeri (yerel), yönü ve türü.</summary>
    public struct Slot
    {
        public Vector3 pos; public float rotY; public ContainerKind kind;
        public Slot(Vector3 p, float r, ContainerKind k) { pos = p; rotY = r; kind = k; }
    }

    /// <summary>
    /// a'dan b'ye düz duvar (yerel XZ). Delikler: (a'dan uzaklık, genişlik, yükseklik).
    /// Deliklerin üstüne lento konur.
    /// </summary>
    public static void Wall(Transform t, Vector2 a, Vector2 b, float y0, float h, Material mat, params Vector3[] holes)
    {
        Vector2 dir = b - a;
        float len = dir.magnitude;
        dir /= len;
        float rotY = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg; // kutunun yerel X'i duvar boyunca
        var list = new List<Vector3>(holes);
        list.Sort((p, q) => p.x.CompareTo(q.x));

        void Seg(float s, float e, float yb, float yt)
        {
            if (e - s < 0.02f || yt - yb < 0.02f) return;
            var m = a + dir * ((s + e) / 2f);
            Box(t, new Vector3(m.x, (yb + yt) / 2f, m.y), new Vector3(e - s, yt - yb, WallThick), mat, new Vector3(0, rotY, 0), true, "Duvar");
        }

        float cur = 0f;
        foreach (var hole in list)
        {
            float s = hole.x - hole.y / 2f, e = hole.x + hole.y / 2f;
            Seg(cur, s, y0, y0 + h);
            Seg(s, e, y0 + hole.z, y0 + h); // lento
            cur = e;
        }
        Seg(cur, len, y0, y0 + h);
    }

    /// <summary>Girilebilen evin dış duvarları (kapı boşluklarıyla), zemini ve tavanı.</summary>
    static void HollowShell(Transform t, HouseOptions o, Material wallMat, float plinth)
    {
        float w = o.width, d = o.depth, hw = o.wallHeight, k = WallThick / 2f;
        var front = new Vector3(w / 2f, DoorWidth, DoorHeight);
        Wall(t, new Vector2(-w / 2, d / 2 - k), new Vector2(w / 2, d / 2 - k), plinth, hw, wallMat, front);
        if (o.backDoor)
            Wall(t, new Vector2(-w / 2, -d / 2 + k), new Vector2(w / 2, -d / 2 + k), plinth, hw, wallMat, new Vector3(o.backDoorX + w / 2, DoorWidth, DoorHeight));
        else
            Wall(t, new Vector2(-w / 2, -d / 2 + k), new Vector2(w / 2, -d / 2 + k), plinth, hw, wallMat);
        if (o.sideDoor)
            Wall(t, new Vector2(-w / 2 + k, -d / 2), new Vector2(-w / 2 + k, d / 2), plinth, hw, wallMat, new Vector3(d * 0.75f, DoorWidth, DoorHeight));
        else
            Wall(t, new Vector2(-w / 2 + k, -d / 2), new Vector2(-w / 2 + k, d / 2), plinth, hw, wallMat);
        Wall(t, new Vector2(w / 2 - k, -d / 2), new Vector2(w / 2 - k, d / 2), plinth, hw, wallMat);

        // Ahşap döşeme ve tavan (çatının içi görünmesin)
        Box(t, new Vector3(0, plinth + 0.02f, 0), new Vector3(w - 0.4f, 0.04f, d - 0.4f), M.darkWood, default, false, "Döşeme");
        for (int i = 0; i < 6; i++)
            Box(t, new Vector3(-w / 2 + 0.3f + i * (w - 0.6f) / 5f, plinth + 0.045f, 0), new Vector3(0.03f, 0.01f, d - 0.5f), M.wood);
        Box(t, new Vector3(0, plinth + hw - 0.04f, 0), new Vector3(w, 0.08f, d), M.wood, default, false, "Tavan");
        foreach (var x in new[] { -w * 0.25f, w * 0.25f })
            Box(t, new Vector3(x, plinth + hw - 0.14f, 0), new Vector3(0.16f, 0.14f, d - 0.3f), M.timber);
    }

    /// <summary>Menteşeli kapı: Door bileşeni, dönen kanat, çerçeve. pos: kapı boşluğunun ortası (zemin hizası).</summary>
    static void DoorAt(Transform t, Vector3 pos, float rotY, bool locked, string name)
    {
        var g = Group(t, name, pos, rotY);
        // Çerçeve
        foreach (var s in new[] { -1f, 1f })
            Box(g, new Vector3(s * (DoorWidth / 2 + 0.05f), DoorHeight / 2, 0.06f), new Vector3(0.12f, DoorHeight + 0.05f, 0.28f), M.timber);
        Box(g, new Vector3(0, DoorHeight + 0.05f, 0.06f), new Vector3(DoorWidth + 0.3f, 0.14f, 0.28f), M.timber);

        // Kanat: menteşe sol kenarda, içeri doğru (-Z) açılır
        var pivot = Group(g, "Kanat", new Vector3(-DoorWidth / 2, 0, 0));
        Box(pivot, new Vector3(DoorWidth / 2, DoorHeight / 2, 0), new Vector3(DoorWidth - 0.04f, DoorHeight - 0.04f, 0.06f), M.darkWood, default, true, "Kanat Gövdesi");
        for (int i = 0; i < 4; i++)
            Box(pivot, new Vector3(0.15f + i * 0.3f, DoorHeight / 2, 0.035f), new Vector3(0.27f, DoorHeight - 0.12f, 0.02f), i % 2 == 0 ? M.darkWood : M.wood);
        foreach (var y in new[] { 0.5f, 1.6f })
            Box(pivot, new Vector3(DoorWidth / 2, y, 0.05f), new Vector3(DoorWidth - 0.2f, 0.08f, 0.02f), M.metal);
        Ball(pivot, new Vector3(DoorWidth - 0.15f, 1.0f, 0.07f), Vector3.one * 0.07f, M.metal);
        if (locked)
        {
            Box(pivot, new Vector3(DoorWidth - 0.15f, 1.15f, 0.08f), new Vector3(0.14f, 0.18f, 0.05f), M.gold);
            Box(pivot, new Vector3(DoorWidth / 2, 1.1f, 0.07f), new Vector3(DoorWidth + 0.1f, 0.12f, 0.03f), M.metal, new Vector3(0, 0, 8f));
        }

        var door = g.gameObject.AddComponent<Door>();
        door.panel = pivot;
        door.locked = locked;
        door.openAngle = 100f;
    }

    // ================= EŞYALAR =================

    static void Table(Transform t, Vector3 pos, float rotY, Vector2 size)
    {
        var g = Group(t, "Masa", pos, rotY);
        Box(g, new Vector3(0, 0.76f, 0), new Vector3(size.x, 0.05f, size.y), M.wood, default, true);
        foreach (var sx in new[] { -1f, 1f })
            foreach (var sz in new[] { -1f, 1f })
                Box(g, new Vector3(sx * (size.x / 2 - 0.06f), 0.37f, sz * (size.y / 2 - 0.06f)), new Vector3(0.06f, 0.74f, 0.06f), M.darkWood);
        if (Chance(0.6f)) Cyl(g, new Vector3(R(-0.2f, 0.2f), 0.84f, R(-0.1f, 0.1f)), 0.1f, 0.12f, M.candle);
        if (Chance(0.5f)) ReadablePaper(g, new Vector3(R(-0.25f, 0.25f), 0.79f, R(-0.15f, 0.15f)));
    }

    static int noteCounter;
    public static void ResetCounters() => noteCounter = 0;

    /// <summary>Okunabilen kâğıt: [E] ile köylülerin notlarından biri okunur.</summary>
    public static void ReadablePaper(Transform t, Vector3 pos)
    {
        var p = Box(t, pos, new Vector3(0.2f, 0.01f, 0.28f), M.paper, new Vector3(0, R(0, 90), 0), false, "Not");
        var col = p.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(2.5f, 25f, 1.8f); // kâğıt çok ince; bakması kolay olsun (ölçek: 0.2 x 0.01 x 0.28)
        p.AddComponent<ReadableNote>().index = noteCounter++ % ReadableNote.Count;
    }

    static void Chair(Transform t, Vector3 pos, float rotY, bool fallen = false)
    {
        var g = Group(t, "Sandalye", pos, rotY);
        if (fallen) g.localRotation = Quaternion.Euler(0, rotY, 85f);
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(0.42f, 0.04f, 0.42f), M.wood);
        foreach (var sx in new[] { -1f, 1f })
            foreach (var sz in new[] { -1f, 1f })
                Box(g, new Vector3(sx * 0.18f, 0.22f, sz * 0.18f), new Vector3(0.04f, 0.45f, 0.04f), M.darkWood);
        Box(g, new Vector3(0, 0.72f, -0.19f), new Vector3(0.42f, 0.5f, 0.04f), M.wood);
    }

    static void Bed(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Yatak", pos, rotY);
        Box(g, new Vector3(0, 0.25f, 0), new Vector3(0.95f, 0.3f, 1.95f), M.darkWood, default, true);
        Box(g, new Vector3(0, 0.45f, 0.05f), new Vector3(0.88f, 0.12f, 1.8f), M.clothWhite);
        Box(g, new Vector3(0, 0.53f, -0.7f), new Vector3(0.6f, 0.1f, 0.3f), M.clothWhite);
        Box(g, new Vector3(R(-0.05f, 0.05f), 0.52f, 0.35f), new Vector3(0.9f, 0.05f, 1.0f), M.cloth, new Vector3(0, R(-6, 6), 0));
        Box(g, new Vector3(0, 0.6f, -0.98f), new Vector3(0.95f, 0.8f, 0.06f), M.darkWood);
    }

    static void Shelf(Transform t, Vector3 pos, float rotY)
    {
        var g = Group(t, "Raf", pos, rotY);
        foreach (var y in new[] { 1.1f, 1.5f })
        {
            Box(g, new Vector3(0, y, 0), new Vector3(0.9f, 0.03f, 0.22f), M.wood);
            for (int i = 0; i < 3; i++)
                if (Chance(0.6f)) Cyl(g, new Vector3(-0.3f + i * 0.3f, y + 0.09f, 0), 0.1f, 0.16f, Chance(0.5f) ? M.glass : M.food);
        }
    }

    static void Rug(Transform t, Vector3 pos, float rotY, Vector2 size)
    {
        Box(t, pos + new Vector3(0, 0.055f, 0), new Vector3(size.x, 0.01f, size.y), M.cloth, new Vector3(0, rotY, 0));
    }

    /// <summary>
    /// Sıradan ev: önde oturma odası, arkada yatak odası. Kapların konacağı yerleri döndürür.
    /// </summary>
    public static List<Slot> FurnishSmallHouse(Transform t, HouseOptions o, Material wallMat)
    {
        float w = o.width, d = o.depth, hw = o.wallHeight, plinth = 0.45f, k = WallThick;
        float zp = -d * 0.1f;   // ara duvar
        float doorX = w * 0.2f; // ara duvardaki kapı boşluğu
        Wall(t, new Vector2(-w / 2 + k, zp), new Vector2(w / 2 - k, zp), plinth, hw, wallMat, new Vector3(doorX + w / 2 - k, 1.0f, 2.1f));

        var slots = new List<Slot>();
        float y = plinth + 0.05f;
        // Yatak odası: yatak arka duvarın solunda, çekmece arka duvarın sağında
        Bed(t, new Vector3(-w / 2 + k + 1.0f, y, -d / 2 + k + 0.5f), 90f);
        slots.Add(new Slot(new Vector3(w / 2 - k - 0.5f, y, -d / 2 + k + 0.25f), 0f, Chance(0.6f) ? ContainerKind.Cekmece : ContainerKind.Dolap));
        if (o.abandoned) Chair(t, new Vector3(w / 2 - k - 1.4f, y, zp - 0.6f), R(0, 360), true);

        // Oturma odası: sol duvarda dolap, ön sol köşede masa ve sandalye, ön sağ köşede sandık
        slots.Add(new Slot(new Vector3(-w / 2 + k + 0.27f, y, zp + k / 2 + 0.65f), 90f, Chance(0.7f) ? ContainerKind.Dolap : ContainerKind.Cekmece));
        Table(t, new Vector3(-w / 2 + k + 0.6f, y, d / 2 - k - 0.75f), 90f, new Vector2(0.95f, 0.7f));
        Chair(t, new Vector3(-w / 2 + k + 0.6f, y, d / 2 - k - 1.45f), 0f, o.abandoned && Chance(0.4f));
        if (Chance(0.6f)) slots.Add(new Slot(new Vector3(w / 2 - k - 0.32f, y, d / 2 - k - 0.6f), -90f, Chance(0.6f) ? ContainerKind.Sandik : ContainerKind.Fici));
        Shelf(t, new Vector3(w / 2 - k - 0.12f, y, zp + 1.0f), -90f);
        Rug(t, new Vector3(0, y, (zp + d / 2) / 2f), 0f, new Vector2(1.4f, 1.0f));
        if (o.lit) PointLight(t, new Vector3(0, plinth + 2.0f, zp - 1.0f), new Color(1f, 0.6f, 0.3f), 4f, 0.6f);
        return slots;
    }

    /// <summary>
    /// Fısıltılı ev (8x8): önde geniş hol, arkada yan yana üç oda. Her odanın arka duvarında bir kutu.
    /// Dönen listede ilk üç yer odalardaki kutulardır (soldan sağa).
    /// </summary>
    public static List<Slot> FurnishWhisperHouse(Transform t, HouseOptions o, Material wallMat)
    {
        float w = o.width, d = o.depth, hw = o.wallHeight, plinth = 0.45f, k = WallThick;
        float zp = -0.5f;
        float third = (w - 2 * k) / 3f;
        float x1 = -w / 2 + k + third, x2 = x1 + third;
        float[] centers = { (-w / 2 + k + x1) / 2f, (x1 + x2) / 2f, (x2 + w / 2 - k) / 2f };

        // Hol ile odalar arasındaki duvar (her odaya bir kapı boşluğu) ve odaları ayıran duvarlar
        var holes = new Vector3[3];
        for (int i = 0; i < 3; i++) holes[i] = new Vector3(centers[i] - (-w / 2 + k), 0.95f, 2.1f);
        Wall(t, new Vector2(-w / 2 + k, zp), new Vector2(w / 2 - k, zp), plinth, hw, wallMat, holes);
        Wall(t, new Vector2(x1, -d / 2 + k), new Vector2(x1, zp), plinth, hw, wallMat);
        Wall(t, new Vector2(x2, -d / 2 + k), new Vector2(x2, zp), plinth, hw, wallMat);

        var slots = new List<Slot>();
        float y = plinth + 0.05f;
        for (int i = 0; i < 3; i++)
            slots.Add(new Slot(new Vector3(centers[i], y, -d / 2 + k + 0.32f), 0f, ContainerKind.Sandik));

        // Oda süsleri: devrik sandalye ve kilim, raf, kiler çuvalları
        Chair(t, new Vector3(centers[0] - 0.7f, y, zp - 1.5f), R(0, 360), true);
        Rug(t, new Vector3(centers[0], y, zp - 1.6f), 0f, new Vector2(1.2f, 1.4f));
        Shelf(t, new Vector3(x2 - 0.12f, y, zp - 1.2f), -90f);
        Chair(t, new Vector3(centers[1] + 0.5f, y, zp - 0.9f), R(0, 360), true);
        Sack(t, new Vector3(centers[2] + 0.6f, y, zp - 0.9f));
        Sack(t, new Vector3(centers[2] - 0.5f, y, zp - 1.6f));

        // Hol: masa, devrilmiş sandalyeler, sağ duvarda dolap, duvarda ayna gibi kararmış çerçeveler
        Table(t, new Vector3(w * 0.15f, y, 1.8f), 0f, new Vector2(1.4f, 0.8f));
        Chair(t, new Vector3(w * 0.15f - 0.9f, y, 1.8f), 90f, true);
        Chair(t, new Vector3(w * 0.15f + 0.9f, y, 1.6f), -90f);
        slots.Add(new Slot(new Vector3(w / 2 - k - 0.27f, y, 0.9f), -90f, ContainerKind.Dolap));
        for (int i = 0; i < 3; i++)
            Box(t, new Vector3(-1.5f + i * 1.4f, plinth + 1.7f, zp + k / 2 + 0.02f), new Vector3(0.5f, 0.65f, 0.03f), M.darkWood);
        Rug(t, new Vector3(0, y, 1.6f), 0f, new Vector2(3f, 1.6f));
        return slots;
    }

    /// <summary>
    /// Büyük ev (8 m ve üstü): önde geniş oturma odası (iki masa, ocak köşesi boş), arkada iki oda:
    /// solda yatak odası, sağda kiler. Kap yerleri FurnishSmallHouse ile aynı sırada:
    /// [0] kilerin arka köşesi, [1] oturma odasının sol duvarı, [2] (varsa) ön sağ köşe, sonra ekler.
    /// Olay eşyaları aynı yerlere gelir: ara duvar ön yüzü solda (ayna, ilanlar), ön sol masa (günlük, radyo),
    /// yatak odasının duvarı (çizimler), kilerin sağı (beşik).
    /// </summary>
    public static List<Slot> FurnishLargeHouse(Transform t, HouseOptions o, Material wallMat)
    {
        float w = o.width, d = o.depth, hw = o.wallHeight, plinth = 0.45f, k = WallThick;
        float zp = -d * 0.1f, doorX = w * 0.2f, split = -w * 0.1f;
        // Ön oda ile arka odalar arasında duvar, kilere açılan kapı boşluğu
        Wall(t, new Vector2(-w / 2 + k, zp), new Vector2(w / 2 - k, zp), plinth, hw, wallMat,
             new Vector3(doorX + w / 2 - k, 1.0f, 2.1f), new Vector3(split - 0.75f + w / 2 - k, 0.9f, 2.1f));
        // Arka odaları ayıran duvar
        Wall(t, new Vector2(split, -d / 2 + k), new Vector2(split, zp), plinth, hw, wallMat);

        var slots = new List<Slot>();
        float y = plinth + 0.05f;
        // [0] kilerin arka sağ köşesi
        slots.Add(new Slot(new Vector3(w / 2 - k - 0.5f, y, -d / 2 + k + 0.25f), 0f, Chance(0.5f) ? ContainerKind.Cekmece : ContainerKind.Dolap));
        // [1] oturma odasının sol duvarı
        slots.Add(new Slot(new Vector3(-w / 2 + k + 0.27f, y, zp + k / 2 + 0.65f), 90f, Chance(0.7f) ? ContainerKind.Dolap : ContainerKind.Cekmece));
        // [2] ön sağ köşe
        if (Chance(0.7f)) slots.Add(new Slot(new Vector3(w / 2 - k - 0.32f, y, d / 2 - k - 0.6f), -90f, Chance(0.6f) ? ContainerKind.Sandik : ContainerKind.Fici));
        // Yatak odası: yatak arka duvarda, ayak ucunda sandık
        Bed(t, new Vector3(-w / 2 + k + 1.0f, y, -d / 2 + k + 0.5f), 90f);
        slots.Add(new Slot(new Vector3(-w / 2 + k + 0.35f, y, zp - 0.55f), 90f, ContainerKind.Sandik));
        Rug(t, new Vector3((-w / 2 + split) / 2f, y, (zp - d / 2) / 2f + 0.3f), 0f, new Vector2(1.2f, 1.0f));
        // Kiler: raf ve çuvallar (arka kapının önünü kapatmasınlar)
        Shelf(t, new Vector3(w / 2 - k - 0.12f, y, -d / 2 + k + 1.3f), -90f);
        Sack(t, new Vector3(split + 0.45f, y, zp - 0.6f));
        if (Chance(0.6f)) Sack(t, new Vector3(split + 0.45f, y, zp - 1.3f));
        // Oturma odası: ön solda masa, sol ortada ikinci masa ve sandalyeler, raflar, kilimler
        Table(t, new Vector3(-w / 2 + k + 0.6f, y, d / 2 - k - 0.75f), 90f, new Vector2(0.95f, 0.7f));
        Chair(t, new Vector3(-w / 2 + k + 0.6f, y, d / 2 - k - 1.45f), 0f, o.abandoned && Chance(0.4f));
        var mid = new Vector3(-w * 0.18f, y, (zp + d / 2) / 2f + 0.1f);
        Table(t, mid, 0f, new Vector2(1.5f, 0.85f));
        Chair(t, mid + new Vector3(0, 0, -0.75f), 0f, o.abandoned && Chance(0.5f));
        Chair(t, mid + new Vector3(0, 0, 0.75f), 180f);
        Shelf(t, new Vector3(w / 2 - k - 0.12f, y, zp + 1.0f), -90f);
        Shelf(t, new Vector3(-w * 0.3f, y, d / 2 - k - 0.12f), 180f);
        Rug(t, new Vector3(0, y, (zp + d / 2) / 2f), 0f, new Vector2(2.4f, 1.6f));
        if (o.lit) PointLight(t, new Vector3(0, plinth + 2.2f, zp + 1.5f), new Color(1f, 0.6f, 0.3f), 6f, 0.6f);
        return slots;
    }
}
