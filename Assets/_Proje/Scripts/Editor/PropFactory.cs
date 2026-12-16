using UnityEngine;
using static Shapes;

/// <summary>
/// Köydeki ayrıntılı nesneler: evler, dükkân, fenerler, kuyu, şapel, değirmen,
/// mezarlık, çiftlik, kulübe, ağaçlar, fıçılar... Hepsi basit şekillerin birleşimidir.
/// Her nesnenin önü +Z yönüne bakar; tabanı y=0'dadır.
/// </summary>
public static partial class PropFactory
{
    public static BuildMats M;

    static float R(float a, float b) => Random.Range(a, b);
    static bool Chance(float p) => Random.value < p;

    // ================= EV =================

    public class HouseOptions
    {
        public float width = 5.5f, depth = 6f, wallHeight = 3f, roofHeight = 2.1f;
        public bool lit;          // pencereler yanıyor
        public bool abandoned;    // kırık kepenkler, çakılı tahtalar
        public bool redRoof;
        public Material wall;
        public bool enterable;    // içi boş, kapısı açılır, içine girilir
        public bool sideDoor;     // sol duvarda ikinci kapı (kaçış yolu)
        public bool locked;       // ön kapı kilitli
        public bool backDoor;     // arka duvarda kaçış kapısı
        public float backDoorX;   // arka kapının yeri (yerel x)
        public bool annex;        // sağ yanda alçak ek bina (silüet çeşitliliği)
        public bool porch;        // ön kapıda direkli sundurma
        public Material roofMat;  // boşsa rastgele
    }

    public static Transform House(Transform parent, string name, Vector3 pos, float rotY, HouseOptions o)
    {
        var t = Group(parent, name, pos, rotY);
        BuildHouseBody(t, o);
        return t;
    }

    public static void BuildHouseBody(Transform t, HouseOptions o)
    {
        float w = o.width, d = o.depth, hw = o.wallHeight, plinth = 0.45f;
        if (o.wall == null) o.wall = Chance(0.5f) ? M.plaster : M.plasterDirty;
        var wallMat = o.wall;

        // Taş temel ve köşe taşları
        Box(t, new Vector3(0, plinth / 2, 0), new Vector3(w + 0.3f, plinth, d + 0.3f), M.stone, default, true, "Temel");
        for (int i = 0; i < 10; i++)
        {
            float px = R(-w / 2, w / 2), side = Chance(0.5f) ? 1 : -1;
            Box(t, new Vector3(px, R(0.1f, 0.35f), side * (d / 2 + 0.16f)), new Vector3(R(0.3f, 0.6f), R(0.15f, 0.25f), 0.08f), M.darkStone);
        }

        // Duvarlar (çarpışmalı). Girilebilen evde içi boş duvarlar, kapı boşlukları, zemin ve tavan.
        float wy = plinth + hw / 2;
        if (o.enterable) HollowShell(t, o, wallMat, plinth);
        else Box(t, new Vector3(0, wy, 0), new Vector3(w, hw, d), wallMat, default, true, "Duvarlar");

        // Ahşap iskelet (köşe dikmeleri, kuşaklar, çaprazlar)
        float top = plinth + hw;
        foreach (var cx in new[] { -w / 2, w / 2 })
            foreach (var cz in new[] { -d / 2, d / 2 })
                Box(t, new Vector3(cx, wy, cz), new Vector3(0.24f, hw + 0.05f, 0.24f), M.timber);
        foreach (var y in new[] { plinth + 0.08f, plinth + hw * 0.55f, top - 0.08f })
        {
            Box(t, new Vector3(0, y, d / 2 + 0.03f), new Vector3(w + 0.1f, 0.16f, 0.1f), M.timber);
            Box(t, new Vector3(0, y, -d / 2 - 0.03f), new Vector3(w + 0.1f, 0.16f, 0.1f), M.timber);
            Box(t, new Vector3(w / 2 + 0.03f, y, 0), new Vector3(0.1f, 0.16f, d + 0.1f), M.timber);
            Box(t, new Vector3(-w / 2 - 0.03f, y, 0), new Vector3(0.1f, 0.16f, d + 0.1f), M.timber);
        }
        // Yan duvarlarda çapraz destekler
        float diagLen = Mathf.Sqrt(hw * 0.45f * hw * 0.45f + (d * 0.3f) * (d * 0.3f));
        float diagAng = Mathf.Atan2(hw * 0.45f, d * 0.3f) * Mathf.Rad2Deg;
        foreach (var sx in new[] { -1f, 1f })
            foreach (var sz in new[] { -1f, 1f })
                Box(t, new Vector3(sx * (w / 2 + 0.04f), plinth + hw * 0.775f, sz * d * 0.3f), new Vector3(0.08f, 0.13f, diagLen), M.timber, new Vector3(sz * diagAng * -1f, 0, 0));

        // Çatı
        var roofMat = o.roofMat != null ? o.roofMat : o.redRoof ? M.roofRed : (Chance(0.3f) ? M.thatch : M.roof);
        MeshGen.Place(t, MeshGen.Prism(), new Vector3(0, top, 0), new Vector3(w + 0.9f, o.roofHeight, d + 0.9f), Vector3.zero, roofMat, false, "Çatı");
        // Çatıyı 90 derece çevir: sırt evin genişliği boyunca uzansın
        t.Find("Çatı").localRotation = Quaternion.Euler(0, 90, 0);
        t.Find("Çatı").localScale = new Vector3(d + 0.9f, o.roofHeight, w + 0.9f);
        Box(t, new Vector3(0, top + o.roofHeight + 0.02f, 0), new Vector3(w + 1f, 0.14f, 0.14f), M.timber, default, false, "Mahya");
        // Alın tahtaları
        foreach (var sz in new[] { -1f, 1f })
        {
            float a = Mathf.Atan2(o.roofHeight, (d + 0.9f) / 2) * Mathf.Rad2Deg;
            float len = Mathf.Sqrt(o.roofHeight * o.roofHeight + (d + 0.9f) * (d + 0.9f) / 4);
            Box(t, new Vector3(sz * (w / 2 + 0.46f), top + o.roofHeight / 2, d / 4 + 0.22f), new Vector3(0.06f, 0.18f, len), M.timber, new Vector3(a, 0, 0));
            Box(t, new Vector3(sz * (w / 2 + 0.46f), top + o.roofHeight / 2, -d / 4 - 0.22f), new Vector3(0.06f, 0.18f, len), M.timber, new Vector3(-a, 0, 0));
        }

        // Baca
        float chx = Chance(0.5f) ? w * 0.28f : -w * 0.28f;
        Box(t, new Vector3(chx, top + o.roofHeight * 0.75f, -d * 0.2f), new Vector3(0.6f, o.roofHeight * 1.2f, 0.6f), M.stone, default, false, "Baca");
        Box(t, new Vector3(chx, top + o.roofHeight * 1.37f, -d * 0.2f), new Vector3(0.72f, 0.1f, 0.72f), M.darkStone);

        // Kapı
        float fz = d / 2 + 0.02f;
        if (o.enterable)
        {
            DoorAt(t, new Vector3(0, plinth, d / 2 - 0.1f), 0f, o.locked, "Ön Kapı");
        }
        else
        {
            Box(t, new Vector3(0, plinth + 1.05f, fz + 0.04f), new Vector3(1.25f, 2.2f, 0.06f), M.timber, default, false, "Kapı Kasası");
            for (int i = 0; i < 4; i++)
                Box(t, new Vector3(-0.39f + i * 0.26f, plinth + 1.0f, fz + 0.07f), new Vector3(0.24f, 1.95f, 0.05f), i % 2 == 0 ? M.darkWood : M.wood);
            Box(t, new Vector3(0, plinth + 0.5f, fz + 0.1f), new Vector3(0.95f, 0.08f, 0.03f), M.metal);
            Box(t, new Vector3(0, plinth + 1.5f, fz + 0.1f), new Vector3(0.95f, 0.08f, 0.03f), M.metal);
            Ball(t, new Vector3(0.35f, plinth + 1.0f, fz + 0.12f), Vector3.one * 0.07f, M.metal);
        }
        Box(t, new Vector3(0, 0.12f, fz + 0.45f), new Vector3(1.4f, 0.24f, 0.5f), M.stone, default, true, "Basamak");
        Box(t, new Vector3(0, 0.32f, fz + 0.25f), new Vector3(1.3f, 0.2f, 0.4f), M.stone, default, true);
        if (o.enterable)
        {
            var vol = t.gameObject.AddComponent<HouseVolume>();
            vol.center = new Vector3(0, plinth + hw / 2, 0);
            vol.half = new Vector3(w / 2 - 0.15f, hw / 2, d / 2 - 0.15f);
        }
        if (o.enterable && o.backDoor)
        {
            DoorAt(t, new Vector3(o.backDoorX, plinth, -d / 2 + 0.1f), 180f, false, "Arka Kapı");
            Box(t, new Vector3(o.backDoorX, 0.12f, -d / 2 - 0.45f), new Vector3(1.4f, 0.24f, 0.5f), M.stone, default, true);
            Box(t, new Vector3(o.backDoorX, 0.32f, -d / 2 - 0.25f), new Vector3(1.3f, 0.2f, 0.4f), M.stone, default, true);
        }
        if (o.porch) Porch(t, w, plinth, hw, fz, roofMat);
        if (o.annex) Annex(t, o, wallMat, roofMat, plinth);
        if (o.sideDoor)
        {
            DoorAt(t, new Vector3(-w / 2 + 0.1f, plinth, d * 0.25f), -90f, false, "Yan Kapı");
            Box(t, new Vector3(-w / 2 - 0.45f, 0.12f, d * 0.25f), new Vector3(0.5f, 0.24f, 1.4f), M.stone, default, true);
            Box(t, new Vector3(-w / 2 - 0.25f, 0.32f, d * 0.25f), new Vector3(0.4f, 0.2f, 1.3f), M.stone, default, true);
        }
        if (!o.enterable && o.abandoned && Chance(0.6f))
            for (int i = 0; i < 2; i++)
                Box(t, new Vector3(0, plinth + 0.8f + i * 0.6f, fz + 0.16f), new Vector3(1.5f, 0.18f, 0.04f), M.wood, new Vector3(0, 0, i == 0 ? 18 : -14));

        // Pencereler: ön, yanlar, arka
        Window(t, new Vector3(-w * 0.3f, plinth + 1.6f, fz), 0f, o);
        Window(t, new Vector3(w * 0.3f, plinth + 1.6f, fz), 0f, o);
        if (!o.annex) Window(t, new Vector3(w / 2 + 0.02f, plinth + 1.6f, 0), 90f, o);
        Window(t, new Vector3(-w / 2 - 0.02f, plinth + 1.6f, 0), -90f, o);
        Window(t, new Vector3(o.backDoor ? -w * 0.28f : 0, plinth + 1.6f, -d / 2 - 0.02f), 180f, o);
        if (w > 7.5f) { Window(t, new Vector3(-w * 0.42f, plinth + 1.6f, fz), 0f, o); Window(t, new Vector3(w * 0.42f, plinth + 1.6f, fz), 0f, o); }

        if (o.lit) PointLight(t, new Vector3(0, plinth + 1.8f, 0), new Color(1f, 0.62f, 0.3f), Mathf.Max(w, d) + 2f, 1.1f).gameObject.AddComponent<LightFlicker>().amount = 0.15f;

        // Süsler: kapı feneri, çuval, odun yığını
        // (Açılamayan fıçı/sandık koymuyoruz; açılabilen kaplar WorldBuilder'da evin arkasına ve yanına konuyor.)
        HangingLantern(t, new Vector3(0.95f, plinth + 2.1f, fz + 0.25f), o.lit);
        if (Chance(0.4f)) Sack(t, new Vector3(-w * 0.5f + 0.4f, 0, fz + 0.6f));
        if (!o.annex && Chance(0.5f)) WoodPile(t, new Vector3(w / 2 + 0.6f, 0, -d * 0.15f), 90f);
        if (o.abandoned && Chance(0.3f)) Doll(t, new Vector3(-0.7f, 0.45f, fz + 0.35f), R(-40, 40));
    }

    /// <summary>Ön kapıda iki direkli, eğimli çatılı sundurma.</summary>
    static void Porch(Transform t, float w, float plinth, float hw, float fz, Material roofMat)
    {
        float pw = Mathf.Min(3.4f, w * 0.55f), depth = 1.7f, hi = plinth + 2.75f, lo = plinth + 2.35f;
        foreach (var sx in new[] { -1f, 1f })
            Box(t, new Vector3(sx * (pw / 2 - 0.1f), lo / 2, fz + depth - 0.1f), new Vector3(0.16f, lo, 0.16f), M.timber, default, true);
        float len = Mathf.Sqrt(depth * depth + (hi - lo) * (hi - lo));
        float a = Mathf.Atan2(hi - lo, depth) * Mathf.Rad2Deg;
        Box(t, new Vector3(0, (hi + lo) / 2 + 0.06f, fz + depth / 2), new Vector3(pw + 0.3f, 0.08f, len + 0.2f), roofMat == M.thatch ? M.thatch : M.darkWood, new Vector3(a, 0, 0));
        Box(t, new Vector3(0, lo, fz + depth - 0.1f), new Vector3(pw, 0.14f, 0.14f), M.timber);
        Box(t, new Vector3(0, 0.05f, fz + depth / 2 + 0.3f), new Vector3(pw, 0.1f, depth), M.wood, default, false);
    }

    /// <summary>Sağ yanda alçak ek bina (kiler, ahırcık): evlerin silüeti birbirine benzemesin.</summary>
    static void Annex(Transform t, HouseOptions o, Material wallMat, Material roofMat, float plinth)
    {
        float aw = Mathf.Clamp(o.width * 0.4f, 2.2f, 3.4f), ad = o.depth * 0.6f, ah = o.wallHeight * 0.72f;
        float x = o.width / 2 + aw / 2, z = -o.depth / 2 + ad / 2;
        Box(t, new Vector3(x, plinth / 2, z), new Vector3(aw + 0.2f, plinth, ad + 0.2f), M.stone, default, true);
        Box(t, new Vector3(x, plinth + ah / 2, z), new Vector3(aw, ah, ad), Chance(0.5f) ? M.wood : wallMat, default, true, "Ek Bina");
        float a = Mathf.Atan2(0.8f, aw) * Mathf.Rad2Deg;
        Box(t, new Vector3(x, plinth + ah + 0.4f, z), new Vector3(aw + 0.6f, 0.1f, ad + 0.5f), roofMat, new Vector3(0, 0, -a));
        Box(t, new Vector3(x + aw / 2 + 0.01f, plinth + 0.95f, z), new Vector3(0.04f, 1.8f, 0.9f), M.darkWood);
        foreach (var y in new[] { 0.5f, 1.4f }) Box(t, new Vector3(x + aw / 2 + 0.03f, plinth + y, z), new Vector3(0.03f, 0.08f, 0.8f), M.metal);
    }

    static void Window(Transform t, Vector3 pos, float rotY, HouseOptions o)
    {
        var g = Group(t, "Pencere", pos, rotY);
        bool lit = o.lit && Chance(0.75f);
        Box(g, new Vector3(0, 0, 0.03f), new Vector3(0.95f, 1.05f, 0.06f), M.timber);
        Box(g, new Vector3(0, 0, 0.05f), new Vector3(0.78f, 0.88f, 0.04f), lit ? M.windowLit : M.glass);
        Box(g, new Vector3(0, 0, 0.08f), new Vector3(0.06f, 0.9f, 0.04f), M.timber);
        Box(g, new Vector3(0, 0, 0.08f), new Vector3(0.8f, 0.06f, 0.04f), M.timber);
        Box(g, new Vector3(0, -0.58f, 0.1f), new Vector3(1.1f, 0.08f, 0.2f), M.timber);

        if (o.abandoned && Chance(0.45f))
        {
            // Çakılı tahtalar
            Box(g, new Vector3(0, 0.15f, 0.13f), new Vector3(1.1f, 0.16f, 0.04f), M.wood, new Vector3(0, 0, R(-20, -10)));
            Box(g, new Vector3(0, -0.2f, 0.13f), new Vector3(1.1f, 0.16f, 0.04f), M.wood, new Vector3(0, 0, R(10, 25)));
        }
        else
        {
            // Kepenkler (bazıları menteşesinden sarkmış)
            for (int s = -1; s <= 1; s += 2)
            {
                bool broken = o.abandoned && Chance(0.35f);
                var sh = Box(g, new Vector3(s * 0.75f, broken ? -0.2f : 0, 0.06f), new Vector3(0.5f, 1.0f, 0.05f), M.darkWood, new Vector3(0, 0, broken ? s * 25f : 0));
                sh.name = "Kepenk";
                Box(g, new Vector3(s * 0.75f, broken ? -0.2f : 0.2f, 0.09f), new Vector3(0.48f, 0.05f, 0.02f), M.timber);
            }
        }
        if (!o.abandoned && Chance(0.35f))
        {
            Box(g, new Vector3(0, -0.72f, 0.22f), new Vector3(0.9f, 0.18f, 0.22f), M.wood);
            for (int i = 0; i < 4; i++) Ball(g, new Vector3(-0.3f + i * 0.2f, -0.58f, 0.22f), new Vector3(0.12f, 0.1f, 0.12f), M.leaves);
        }
    }

    /// <summary>Yıkık ev görünüşü (onarım istasyonunun yıkık hâli).</summary>
    public static void RuinedHouse(Transform t, HouseOptions o)
    {
        float w = o.width, d = o.depth;
        Box(t, new Vector3(0, 0.2f, 0), new Vector3(w + 0.3f, 0.4f, d + 0.3f), M.stone, default, true, "Temel");
        // Kırık duvar parçaları, düzensiz yükseklikte
        for (int side = 0; side < 4; side++)
        {
            bool alongX = side < 2;
            float len = alongX ? w : d;
            int segs = 5;
            for (int i = 0; i < segs; i++)
            {
                if (Chance(0.25f)) continue;
                float h = R(0.4f, 2.4f);
                float off = -len / 2 + (i + 0.5f) * len / segs;
                var p = alongX ? new Vector3(off, 0.4f + h / 2, (side == 0 ? 1 : -1) * d / 2) : new Vector3((side == 2 ? 1 : -1) * w / 2, 0.4f + h / 2, off);
                var sc = alongX ? new Vector3(len / segs + 0.02f, h, 0.3f) : new Vector3(0.3f, h, len / segs + 0.02f);
                Box(t, p, sc, Chance(0.3f) ? M.ash : M.plasterDirty, default, true, "Kırık Duvar");
            }
        }
        // Kömürleşmiş dikmeler ve çökmüş çatı
        Box(t, new Vector3(-w / 2, 1.6f, d / 2), new Vector3(0.24f, 3.2f, 0.24f), M.ash);
        Box(t, new Vector3(w / 2, 1.1f, -d / 2), new Vector3(0.24f, 2.2f, 0.24f), M.ash, new Vector3(0, 0, 8));
        Box(t, new Vector3(0.5f, 0.8f, 0.3f), new Vector3(w * 0.9f, 0.12f, d * 0.6f), M.roof, new Vector3(18, 10, 22));
        Box(t, new Vector3(-0.6f, 0.6f, -0.8f), new Vector3(w * 0.7f, 0.1f, d * 0.4f), M.thatch, new Vector3(-12, -20, -15));
        for (int i = 0; i < 12; i++)
            Box(t, new Vector3(R(-w / 2, w / 2), R(0.45f, 0.7f), R(-d / 2, d / 2)), new Vector3(R(1f, 2.6f), 0.1f, 0.18f), Chance(0.5f) ? M.ash : M.wood, new Vector3(R(-15, 15), R(0, 180), R(-15, 15)));
        for (int i = 0; i < 10; i++)
            Box(t, new Vector3(R(-w / 2 - 1, w / 2 + 1), R(0.05f, 0.2f), R(-d / 2 - 1, d / 2 + 1)), Vector3.one * R(0.2f, 0.45f), M.stone, new Vector3(R(0, 40), R(0, 90), R(0, 40)));
    }

    // ================= DÜKKÂN =================

    /// <summary>Hüsnü'nün dükkânı: açık tezgâh, saçak, raflar ve dükkâncı.</summary>
    public static Transform Shop(Transform parent, Vector3 pos, float rotY, out ShopCounter counter)
    {
        var t = Group(parent, "Dükkân", pos, rotY);
        var o = new HouseOptions { width = 7f, depth = 6f, wallHeight = 3.2f, roofHeight = 2.2f, lit = true, redRoof = true, wall = M.plaster };
        var body = Group(t, "Bina", new Vector3(0, 0, -1.2f));
        BuildHouseBody(body, o);

        // Ön saçak ve direkler
        float fz = 2.1f;
        Box(t, new Vector3(0, 3.2f, fz + 0.9f), new Vector3(7.6f, 0.12f, 2.6f), M.roofRed, new Vector3(-12, 0, 0), false, "Saçak");
        for (int s = -1; s <= 1; s += 2)
            Box(t, new Vector3(s * 3.5f, 1.55f, fz + 2.0f), new Vector3(0.2f, 3.1f, 0.2f), M.timber);
        // Tabela
        Box(t, new Vector3(0, 3.6f, fz + 2.15f), new Vector3(2.7f, 0.66f, 0.08f), M.darkWood);
        SignQuad(t, new Vector3(0, 3.6f, fz + 2.195f), new Vector3(0, 180, 0), new Vector2(2.6f, 0.6f), "dukkan");
        foreach (var s in new[] { -1f, 1f })
            Cyl(t, new Vector3(s * 1.1f, 3.98f, fz + 2.15f), 0.025f, 0.12f, M.rope);

        // Tezgâh
        var counterGo = Box(t, new Vector3(0, 0.55f, fz + 0.9f), new Vector3(3.4f, 1.1f, 0.8f), M.wood, default, true, "Tezgâh");
        Box(t, new Vector3(0, 1.13f, fz + 0.9f), new Vector3(3.6f, 0.08f, 1.0f), M.darkWood);
        counter = counterGo.AddComponent<ShopCounter>();
        // Tezgâhın üstünde eşyalar
        Box(t, new Vector3(-1.2f, 1.25f, fz + 0.85f), new Vector3(0.3f, 0.18f, 0.25f), M.metal);
        Cyl(t, new Vector3(-0.7f, 1.27f, fz + 0.9f), 0.14f, 0.22f, M.glass);
        Cyl(t, new Vector3(-0.5f, 1.25f, fz + 0.95f), 0.12f, 0.18f, M.food);
        Box(t, new Vector3(0.8f, 1.2f, fz + 0.8f), new Vector3(0.5f, 0.06f, 0.35f), M.paper, new Vector3(0, 12, 0)); // defter
        Cyl(t, new Vector3(1.3f, 1.24f, fz + 0.9f), 0.25f, 0.08f, M.gold); // terazi kefesi
        Cyl(t, new Vector3(1.3f, 1.4f, fz + 0.9f), 0.03f, 0.35f, M.metal);
        HangingLantern(t, new Vector3(-2.6f, 2.9f, fz + 1.6f), true);
        HangingLantern(t, new Vector3(2.6f, 2.9f, fz + 1.6f), true);

        // Raflar (kapıdan görünür)
        for (int i = 0; i < 3; i++)
        {
            Box(t, new Vector3(-2.6f, 0.9f + i * 0.6f, fz + 0.1f), new Vector3(1.2f, 0.06f, 0.4f), M.darkWood);
            Box(t, new Vector3(2.6f, 0.9f + i * 0.6f, fz + 0.1f), new Vector3(1.2f, 0.06f, 0.4f), M.darkWood);
            for (int k = 0; k < 3; k++)
            {
                Cyl(t, new Vector3(-3.0f + k * 0.35f, 1.05f + i * 0.6f, fz + 0.1f), 0.16f, 0.24f, k % 2 == 0 ? M.glass : M.food);
                Box(t, new Vector3(2.2f + k * 0.38f, 1.04f + i * 0.6f, fz + 0.1f), new Vector3(0.28f, 0.22f, 0.25f), k == 1 ? M.cloth : M.wood);
            }
        }
        Sack(t, new Vector3(-3.2f, 0, fz + 1.6f));
        Sack(t, new Vector3(-2.6f, 0, fz + 2.2f));
        WoodPile(t, new Vector3(3.1f, 0, fz + 1.8f), 20f);
        Sack(t, new Vector3(2.5f, 0, fz + 2.3f));

        // Yaşlı Hüsnü: tezgâhın arkasında hareketsiz duran kambur adam
        Shopkeeper(t, new Vector3(0.2f, 0, fz + 0.1f));

        var zone = t.gameObject.AddComponent<SafeZone>();
        zone.radius = 8f;
        PointLight(t, new Vector3(0, 2.6f, fz + 2.5f), new Color(1f, 0.65f, 0.3f), 13f, 1.6f, true).gameObject.AddComponent<LightFlicker>().amount = 0.1f;
        return t;
    }

    static void Shopkeeper(Transform parent, Vector3 pos)
    {
        var t = Group(parent, "Yaşlı Hüsnü", pos);
        Capsule(t, new Vector3(0, 0.75f, 0), new Vector3(0.45f, 0.75f, 0.35f), M.shopkeeper);
        Capsule(t, new Vector3(0, 1.45f, 0.05f), new Vector3(0.48f, 0.35f, 0.38f), M.shopkeeper, new Vector3(18, 0, 0));
        Ball(t, new Vector3(0, 1.82f, 0.15f), new Vector3(0.24f, 0.28f, 0.25f), M.skin);
        Ball(t, new Vector3(0, 1.72f, 0.24f), new Vector3(0.16f, 0.14f, 0.1f), M.clothWhite); // sakal
        Cyl(t, new Vector3(0, 1.97f, 0.13f), 0.26f, 0.12f, M.darkWood); // takke
        for (int s = -1; s <= 1; s += 2)
        {
            Ball(t, new Vector3(s * 0.06f, 1.86f, 0.27f), Vector3.one * 0.03f, M.monsterSocket); // gözler
            Capsule(t, new Vector3(s * 0.28f, 1.25f, 0.2f), new Vector3(0.14f, 0.35f, 0.14f), M.shopkeeper, new Vector3(-50, 0, s * -10));
            Ball(t, new Vector3(s * 0.25f, 1.15f, 0.48f), Vector3.one * 0.1f, M.skin);
        }
    }

    // ================= KÜÇÜK EŞYALAR =================

    public static void Barrel(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Fıçı", pos, rotY);
        Cyl(t, new Vector3(0, 0.5f, 0), 0.62f, 1.0f, M.wood, default, true);
        Cyl(t, new Vector3(0, 0.5f, 0), 0.68f, 0.18f, M.wood);
        foreach (var y in new[] { 0.15f, 0.85f }) Cyl(t, new Vector3(0, y, 0), 0.66f, 0.05f, M.metal);
        Cyl(t, new Vector3(0, 1.0f, 0), 0.56f, 0.02f, M.darkWood);
    }

    public static void Crate(Transform parent, Vector3 pos, float rotY, float size = 0.8f)
    {
        var t = Group(parent, "Sandık", pos, rotY);
        Box(t, new Vector3(0, size / 2, 0), Vector3.one * size, M.wood, default, true);
        float e = size / 2;
        foreach (var a in new[] { -1f, 1f })
            foreach (var b in new[] { -1f, 1f })
            {
                Box(t, new Vector3(a * e, e, b * e), new Vector3(0.07f, size + 0.02f, 0.07f), M.darkWood);
                Box(t, new Vector3(0, e + a * e, b * e), new Vector3(size + 0.02f, 0.07f, 0.07f), M.darkWood);
                Box(t, new Vector3(a * e, e + b * e, 0), new Vector3(0.07f, 0.07f, size + 0.02f), M.darkWood);
            }
        Box(t, new Vector3(0, e, e + 0.01f), new Vector3(size * 1.3f, 0.07f, 0.03f), M.darkWood, new Vector3(0, 0, 45));
    }

    public static void Sack(Transform parent, Vector3 pos)
    {
        var t = Group(parent, "Çuval", pos, R(0, 360));
        Ball(t, new Vector3(0, 0.3f, 0), new Vector3(0.5f, 0.6f, 0.42f), M.cloth);
        Ball(t, new Vector3(0, 0.14f, 0), new Vector3(0.56f, 0.3f, 0.48f), M.cloth);
        Cyl(t, new Vector3(0, 0.62f, 0), 0.14f, 0.12f, M.cloth);
        Cyl(t, new Vector3(0, 0.58f, 0), 0.18f, 0.04f, M.rope);
    }

    public static void WoodPile(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Odun Yığını", pos, rotY);
        for (int row = 0; row < 4; row++)
            for (int i = 0; i < 6 - row; i++)
                Cyl(t, new Vector3(-0.9f + i * 0.34f + row * 0.17f, 0.15f + row * 0.28f, 0), R(0.24f, 0.3f), 1.0f, Chance(0.5f) ? M.wood : M.bark, new Vector3(90, R(-5, 5), 0), i == 0 && row == 0);
        Box(t, new Vector3(-1.2f, 0.6f, 0), new Vector3(0.1f, 1.2f, 0.1f), M.timber);
        Box(t, new Vector3(1.0f, 0.6f, 0), new Vector3(0.1f, 1.2f, 0.1f), M.timber);
        var col = t.gameObject.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0.6f, 0);
        col.size = new Vector3(2.4f, 1.2f, 1.0f);
    }

    public static void HangingLantern(Transform parent, Vector3 pos, bool lit)
    {
        var t = Group(parent, "Asılı Fener", pos);
        Box(t, new Vector3(0, 0.35f, -0.2f), new Vector3(0.05f, 0.05f, 0.45f), M.metal);
        Cyl(t, new Vector3(0, 0.22f, 0), 0.015f, 0.25f, M.metal);
        Box(t, new Vector3(0, 0, 0), new Vector3(0.2f, 0.26f, 0.2f), lit ? M.lanternLit : M.glass);
        Box(t, new Vector3(0, 0.15f, 0), new Vector3(0.26f, 0.05f, 0.26f), M.metal);
        Box(t, new Vector3(0, -0.15f, 0), new Vector3(0.24f, 0.04f, 0.24f), M.metal);
        if (lit) PointLight(t, Vector3.zero, new Color(1f, 0.6f, 0.25f), 6f, 1.1f).gameObject.AddComponent<LightFlicker>();
    }

    /// <summary>Verandada unutulmuş eski bir bebek. Ürkütücü bir ayrıntı.</summary>
    public static void Doll(Transform parent, Vector3 pos, float rotY)
    {
        var t = Group(parent, "Eski Bebek", pos, rotY);
        Capsule(t, new Vector3(0, 0.12f, 0), new Vector3(0.12f, 0.12f, 0.08f), M.clothWhite);
        Ball(t, new Vector3(0, 0.28f, 0), Vector3.one * 0.12f, M.paper);
        Ball(t, new Vector3(-0.025f, 0.29f, 0.05f), Vector3.one * 0.025f, M.monsterSocket);
        Ball(t, new Vector3(0.025f, 0.29f, 0.05f), Vector3.one * 0.025f, M.monsterSocket);
        Capsule(t, new Vector3(0.07f, 0.1f, 0.04f), new Vector3(0.04f, 0.07f, 0.04f), M.clothWhite, new Vector3(0, 0, 70));
    }

    /// <summary>
    /// Tabela yazısı: dokulu ince bir yüzey. Sadece ön yüzü görünür ve önündeki nesnelerin
    /// arkasında kalır (eski 3B yazı gibi arkadan/içinden görünmez).
    /// Yüzey varsayılan olarak -Z yönüne bakar; rotY=180 ise +Z yönünden okunur.
    /// Dokular: Assets/_Proje/Textures/Tabelalar (tools/gen_signs.py ile üretilir).
    /// </summary>
    public static GameObject SignQuad(Transform parent, Vector3 pos, Vector3 euler, Vector2 size, string texName)
    {
        var tr = M.Textured(texName);
        var go = Part(parent, PrimitiveType.Quad, pos, new Vector3(size.x, size.y, 1f), euler, tr, false, "Yazı: " + texName);
        var r = go.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // İngilizce dokusu varsa (ad_en.png) dile göre değişsin
        if (M.HasTexture(texName + "_en"))
        {
            var ls = go.AddComponent<LocalizedSign>();
            ls.turkish = tr;
            ls.english = M.Textured(texName + "_en");
        }
        return go;
    }

    /// <summary>Türkçe tabela adını dosya adına çevirir (DEĞİRMEN -> degirmen).</summary>
    public static string Slug(string s)
    {
        var sb = new System.Text.StringBuilder();
        foreach (char c in s)
        {
            switch (c)
            {
                case 'Ş': case 'ş': sb.Append('s'); break;
                case 'Ğ': case 'ğ': sb.Append('g'); break;
                case 'İ': case 'ı': case 'I': case 'i': sb.Append('i'); break;
                case 'Ü': case 'ü': sb.Append('u'); break;
                case 'Ö': case 'ö': sb.Append('o'); break;
                case 'Ç': case 'ç': sb.Append('c'); break;
                default: sb.Append(char.ToLowerInvariant(c)); break;
            }
        }
        return sb.ToString();
    }
}
