using System.Collections.Generic;
using System.Text;
using UnityEngine;

public enum ContainerKind { Sandik, Dolap, Cekmece, Fici, Odunluk, KilitliSandik }

/// <summary>
/// Açılabilen kap: sandık, dolap, çekmece, fıçı, odunluk, kilitli sandık.
/// Eşyalar artık yerde durmaz, bunların içinden çıkar. Açmak biraz sürer ve ses çıkarır.
/// Bir kez açılan kap boş kalır (kayıtta hatırlanır).
/// </summary>
public class Container : MonoBehaviour, IInteractable
{
    public static readonly List<Container> All = new List<Container>();

    [Tooltip("Kayıt için benzersiz ad.")]
    public string id;
    public ContainerKind kind;
    [Tooltip("Uzak ve tehlikeli bölgede: daha iyi eşya çıkar.")]
    public bool rich;
    [Tooltip("Rastgele içeriğe ek olarak kesin çıkan eşyalar.")]
    public List<ItemStack> guaranteed = new List<ItemStack>();
    [Tooltip("Rastgele içerik yok, sadece kesin eşyalar (ev olaylarındaki kutular).")]
    public bool noRandomLoot;
    [Tooltip("İçinden dedenin mektubunun bu sayfası çıkar (-1: yok).")]
    public int letterPage = -1;

    /// <summary>Kap açıldığında (ev olayları dinler).</summary>
    public event System.Action<Container> OnOpened;

    [Header("Görünüş (sahne kurucusu doldurur)")]
    public Transform[] moving = new Transform[0];
    public Vector3[] openPos = new Vector3[0];
    public Vector3[] openEuler = new Vector3[0];
    public GameObject hideOnOpen;
    public Light glint;

    public bool Opened { get; private set; }
    bool opening, unlocked;
    float openTimer, openTotal;
    PlayerController opener;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    // ---------- Adlar ----------

    static readonly string[] NamesTr = { "Sandık", "Dolap", "Çekmece", "Fıçı", "Odunluk", "Kilitli sandık" };
    static readonly string[] NamesEn = { "Chest", "Cupboard", "Drawer", "Barrel", "Woodpile", "Locked chest" };
    public string DisplayName => Loc.T(NamesTr[(int)kind], NamesEn[(int)kind]);

    static float OpenSeconds(ContainerKind k)
    {
        switch (k)
        {
            case ContainerKind.Cekmece: return 0.8f;
            case ContainerKind.Dolap: return 1.0f;
            case ContainerKind.Fici: return 1.4f;
            case ContainerKind.Odunluk: return 1.6f;
            case ContainerKind.KilitliSandik: return 1.5f;
            default: return 1.2f;
        }
    }

    public string Prompt
    {
        get
        {
            if (Opened) return $"{DisplayName}  {Loc.T("(boş)", "(empty)")}";
            if (opening)
            {
                int done = Mathf.RoundToInt((1f - openTimer / openTotal) * 10f);
                return Loc.T("Açılıyor  ", "Opening  ") + "[" + new string('=', done) + new string('-', 10 - done) + "]";
            }
            if (kind == ContainerKind.KilitliSandik && !unlocked)
                return Loc.T($"[E] {DisplayName}  (anahtar ya da maymuncuk gerekir)", $"[E] {DisplayName}  (needs a key or a lockpick)");
            return kind == ContainerKind.Odunluk ? Loc.T("[E] Odunluktan tahta al", "[E] Take planks from the woodpile")
                                                 : Loc.T($"[E] {DisplayName} aç", $"[E] Open {DisplayName.ToLower()}");
        }
    }

    // ---------- Açma ----------

    public void Interact(PlayerController player)
    {
        if (Opened || opening) return;
        var gm = GameManager.Instance;

        if (kind == ContainerKind.KilitliSandik && !unlocked)
        {
            if (gm.HasItem(ItemType.Anahtar))
            {
                gm.RemoveItem(ItemType.Anahtar);
                GameHUD.Show(Loc.T("Anahtar kilide oturdu...", "The key fits the lock..."), 2f);
            }
            else if (gm.HasItem(ItemType.Maymuncuk))
            {
                gm.RemoveItem(ItemType.Maymuncuk);
                player.MakeNoise(28f, 2f);
                AudioManager.PlayAt("kapan", transform.position + Vector3.up * 0.5f, 0.6f, 30f);
                GameHUD.Show(Loc.T("Kilidi zorluyorsun... Bu ses uzaktan duyulur!", "You force the lock... That noise carries far!"), 2.5f);
            }
            else
            {
                AudioManager.Play2D("tik", 0.5f, 0.5f);
                GameHUD.Show(Loc.T("Kilitli. Bir anahtar bul ya da dükkândan maymuncuk al.", "Locked. Find a key or buy a lockpick at the shop."), 3f);
                return;
            }
            unlocked = true;
        }

        opening = true;
        opener = player;
        openTotal = openTimer = OpenSeconds(kind);
        player.MakeNoise(kind == ContainerKind.Odunluk || kind == ContainerKind.Fici ? 12f : 8f, openTotal);
        AudioManager.PlayAt("tik", transform.position + Vector3.up * 0.5f, 0.7f, 12f, 0.45f);
    }

    void Update()
    {
        if (!opening) return;
        if (opener == null || !GameFlow.IsPlaying) { opening = false; return; }
        if (Vector3.Distance(opener.transform.position, transform.position) > opener.interactDistance + 1.8f)
        {
            opening = false;
            GameHUD.Show(Loc.T($"{DisplayName} yarıda kaldı.", $"You left the {DisplayName.ToLower()} half open."), 2f);
            return;
        }
        openTimer -= Time.deltaTime;
        if (openTimer > 0f) return;
        opening = false;
        SetOpened();
        GameManager.Instance.MarkCollected(id);
        GiveLoot();
        OnOpened?.Invoke(this);
        if (letterPage >= 0) GameManager.Instance.FoundLetter(letterPage);
    }

    /// <summary>Görünüşü açık hale getirir (kayıttan yüklerken de kullanılır).</summary>
    public void SetOpened()
    {
        Opened = true;
        for (int i = 0; i < moving.Length; i++)
        {
            if (moving[i] == null) continue;
            if (i < openPos.Length) moving[i].localPosition = openPos[i];
            if (i < openEuler.Length) moving[i].localRotation = Quaternion.Euler(openEuler[i]);
        }
        if (hideOnOpen) hideOnOpen.SetActive(false);
        if (glint) glint.enabled = false;
    }

    // ---------- İçerik ----------

    struct Row
    {
        public ItemType item; public int min, max; public float chance;
        public Row(ItemType i, float c, int mn = 1, int mx = 1) { item = i; chance = c; min = mn; max = mx; }
    }

    /// <summary>Bütün rastgele şansların çarpanı (oyun testinde eşya çok bulunuyordu).</summary>
    const float LootScale = 0.5f;

    // Her kap türünün içinden ne çıkabileceği (şans 0..1).
    static Row[] Table(ContainerKind k)
    {
        switch (k)
        {
            case ContainerKind.Sandik:
                return new[]
                {
                    new Row(ItemType.Tahta, 0.35f, 1, 2), new Row(ItemType.Civi, 0.3f, 2, 3), new Row(ItemType.Kibrit, 0.2f, 1, 3),
                    new Row(ItemType.GazYagi, 0.1f), new Row(ItemType.Halat, 0.08f), new Row(ItemType.PilKucuk, 0.1f),
                    new Row(ItemType.Pil, 0.03f), new Row(ItemType.TamirCantasi, 0.05f),
                };
            case ContainerKind.Dolap:
                return new[]
                {
                    new Row(ItemType.Yiyecek, 0.5f, 1, 2), new Row(ItemType.Kibrit, 0.35f, 1, 3), new Row(ItemType.Mum, 0.3f),
                    new Row(ItemType.IlkYardim, 0.1f), new Row(ItemType.PilKucuk, 0.08f), new Row(ItemType.Tutsu, 0.05f),
                };
            case ContainerKind.Cekmece:
                return new[]
                {
                    new Row(ItemType.Mum, 0.2f), new Row(ItemType.PilKucuk, 0.12f), new Row(ItemType.IlkYardim, 0.12f),
                    new Row(ItemType.Tutsu, 0.08f), new Row(ItemType.Kibrit, 0.2f, 1, 2),
                };
            case ContainerKind.Fici:
                return new[]
                {
                    new Row(ItemType.GazYagi, 0.45f), new Row(ItemType.Yiyecek, 0.35f, 1, 2),
                };
            case ContainerKind.Odunluk:
                return new[]
                {
                    new Row(ItemType.Tahta, 1.6f, 1, 2), new Row(ItemType.Civi, 0.3f, 1, 2),
                };
            default:
                return new[] // kilitli sandık
                {
                    new Row(ItemType.Pil, 0.4f), new Row(ItemType.TamirCantasi, 0.4f), new Row(ItemType.Tutsu, 0.3f),
                    new Row(ItemType.IlkYardim, 0.3f), new Row(ItemType.Halat, 0.2f), new Row(ItemType.Tuzak, 0.15f),
                };
        }
    }

    // Akçe: şans, en az, en çok
    static (float chance, int min, int max) Coins(ContainerKind k)
    {
        switch (k)
        {
            case ContainerKind.Sandik: return (0.6f, 1, 3);
            case ContainerKind.Dolap: return (0.35f, 1, 2);
            case ContainerKind.Cekmece: return (0.65f, 1, 4);
            case ContainerKind.Fici: return (0.2f, 1, 2);
            case ContainerKind.Odunluk: return (0f, 0, 0);
            default: return (1f, 4, 8);
        }
    }

    void GiveLoot()
    {
        var gm = GameManager.Instance;
        var found = new Dictionary<ItemType, int>();
        // Eşyalar az çıkar: şanslar yarıya iner ve bir kaptan en fazla bir çeşit rastgele eşya çıkar
        float boost = (rich ? 1.25f : 1f) * LootScale;

        var rolled = new List<Row>();
        foreach (var r in noRandomLoot ? new Row[0] : Table(kind))
            if (Random.value < Mathf.Min(0.9f, r.chance * boost)) rolled.Add(r);
        if (rolled.Count > 0)
        {
            var r = rolled[Random.Range(0, rolled.Count)];
            found[r.item] = Random.Range(r.min, Mathf.Max(r.min, r.max - 1) + 1);
        }
        foreach (var g in guaranteed)
            found[g.type] = (found.TryGetValue(g.type, out var n) ? n : 0) + g.count;

        var c = Coins(kind);
        int coins = !noRandomLoot && Random.value < Mathf.Min(1f, c.chance * 0.6f) ? Random.Range(c.min, c.max + 1) : 0;
        if (rich && coins > 0) coins += 1;

        var sb = new StringBuilder();
        if (coins > 0)
        {
            gm.AddCoins(coins);
            sb.Append(Loc.T($"+{coins} akçe", $"+{coins} coins"));
        }
        foreach (var kv in found)
        {
            gm.AddItem(kv.Key, kv.Value);
            if (sb.Length > 0) sb.Append(",  ");
            sb.Append(ItemDB.Get(kv.Key).name + (kv.Value > 1 ? $" x{kv.Value}" : ""));
        }

        if (sb.Length == 0)
        {
            if (noRandomLoot) return; // ev olayı kendi mesajını gösterir
            AudioManager.Play2D("tik", 0.4f, 0.6f);
            GameHUD.Show(Loc.T("Boş... Sadece toz ve örümcek ağı.", "Empty... Only dust and cobwebs."), 2.5f);
            return;
        }
        AudioManager.Play2D(coins > 0 && found.Count == 0 ? "para" : "topla", 0.8f, 1.1f);
        GameHUD.Show(Loc.T("Buldun: ", "Found: ") + sb, 3.5f);
    }

    // ---------- Model ----------

    /// <summary>Sahne kurucusu için kap oluşturur. Ön yüzü yerel +Z yönüne bakar.</summary>
    public static Container Create(ContainerKind kind, Vector3 groundPos, float rotY, string id, Transform parent, PropMaterials m, bool rich = false)
    {
        var names = NamesTr;
        var root = new GameObject(names[(int)kind]).transform;
        root.SetParent(parent, true);
        root.position = groundPos;
        root.rotation = Quaternion.Euler(0f, rotY, 0f);

        var c = root.gameObject.AddComponent<Container>();
        c.id = id;
        c.kind = kind;
        c.rich = rich;
        var mov = new List<Transform>();
        var pos = new List<Vector3>();
        var eul = new List<Vector3>();

        System.Func<string, Vector3, Transform> Pivot = (name, at) =>
        {
            var t = new GameObject(name).transform;
            t.SetParent(root, false);
            t.localPosition = at;
            return t;
        };
        System.Action<Transform, Vector3, Vector3> Moves = (t, p, e) => { mov.Add(t); pos.Add(p); eul.Add(e); };

        switch (kind)
        {
            case ContainerKind.Sandik:
            case ContainerKind.KilitliSandik:
            {
                bool locked = kind == ContainerKind.KilitliSandik;
                float w = locked ? 1.0f : 0.9f, h = 0.5f, d = 0.55f;
                Shapes.Box(root, new Vector3(0, h / 2, 0), new Vector3(w, h, d), m.wood, default, true);
                Shapes.Box(root, new Vector3(0, h / 2 + 0.03f, 0), new Vector3(w * 0.96f, h * 0.9f, d * 0.92f), m.darkWood); // iç gölge
                foreach (var x in new[] { -w * 0.35f, w * 0.35f })
                    Shapes.Box(root, new Vector3(x, h / 2, 0), new Vector3(0.06f, h + 0.02f, d + 0.02f), locked ? m.metal : m.darkWood);
                var lid = Pivot("Kapak", new Vector3(0, h, -d / 2));
                Shapes.Box(lid, new Vector3(0, 0.07f, d / 2), new Vector3(w + 0.02f, 0.14f, d + 0.02f), m.wood);
                foreach (var x in new[] { -w * 0.35f, w * 0.35f })
                    Shapes.Box(lid, new Vector3(x, 0.075f, d / 2), new Vector3(0.065f, 0.15f, d + 0.04f), locked ? m.metal : m.darkWood);
                if (locked)
                {
                    Shapes.Box(lid, new Vector3(0, -0.02f, d + 0.03f), new Vector3(0.14f, 0.16f, 0.05f), m.gold);
                    Shapes.Box(root, new Vector3(0, h - 0.1f, d / 2 + 0.04f), new Vector3(0.16f, 0.18f, 0.06f), m.metal);
                }
                else Shapes.Box(lid, new Vector3(0, 0.0f, d + 0.02f), new Vector3(0.1f, 0.08f, 0.03f), m.metal);
                Moves(lid, lid.localPosition, new Vector3(-105f, 0, 0));
                break;
            }

            case ContainerKind.Dolap:
            {
                float w = 1.0f, h = 1.8f, d = 0.5f;
                Shapes.Box(root, new Vector3(0, h / 2, -0.02f), new Vector3(w, h, d - 0.04f), m.wood, default, true);
                Shapes.Box(root, new Vector3(0, h / 2, d / 2 - 0.05f), new Vector3(w - 0.1f, h - 0.1f, 0.02f), m.darkWood); // iç
                foreach (var y in new[] { 0.5f, 1.0f, 1.4f })
                    Shapes.Box(root, new Vector3(0, y, d / 2 - 0.12f), new Vector3(w - 0.12f, 0.03f, 0.2f), m.wood);
                Shapes.Box(root, new Vector3(0, h + 0.03f, 0), new Vector3(w + 0.08f, 0.06f, d + 0.06f), m.darkWood);
                var left = Pivot("Kapı sol", new Vector3(-w / 2, 0, d / 2));
                Shapes.Box(left, new Vector3(w / 4, h / 2, 0), new Vector3(w / 2 - 0.01f, h - 0.04f, 0.04f), m.wood);
                Shapes.Ball(left, new Vector3(w / 2 - 0.08f, h * 0.52f, 0.04f), Vector3.one * 0.05f, m.metal);
                var right = Pivot("Kapı sağ", new Vector3(w / 2, 0, d / 2));
                Shapes.Box(right, new Vector3(-w / 4, h / 2, 0), new Vector3(w / 2 - 0.01f, h - 0.04f, 0.04f), m.wood);
                Shapes.Ball(right, new Vector3(-w / 2 + 0.08f, h * 0.52f, 0.04f), Vector3.one * 0.05f, m.metal);
                Moves(left, left.localPosition, new Vector3(0, -105f, 0));
                Moves(right, right.localPosition, new Vector3(0, 105f, 0));
                break;
            }

            case ContainerKind.Cekmece:
            {
                float w = 0.9f, h = 0.8f, d = 0.45f;
                Shapes.Box(root, new Vector3(0, h / 2, 0), new Vector3(w, h, d), m.wood, default, true);
                Shapes.Box(root, new Vector3(0, h + 0.02f, 0), new Vector3(w + 0.06f, 0.04f, d + 0.04f), m.darkWood);
                // Alttaki sabit çekmece
                Shapes.Box(root, new Vector3(0, h * 0.28f, d / 2 + 0.01f), new Vector3(w - 0.08f, h * 0.36f, 0.03f), m.darkWood);
                Shapes.Ball(root, new Vector3(0, h * 0.28f, d / 2 + 0.04f), Vector3.one * 0.05f, m.metal);
                // Üstteki açılan çekmece
                var drawer = Pivot("Çekmece", new Vector3(0, h * 0.7f, 0));
                Shapes.Box(drawer, new Vector3(0, 0, d / 2 + 0.01f), new Vector3(w - 0.08f, h * 0.34f, 0.03f), m.darkWood);
                Shapes.Box(drawer, new Vector3(0, -0.1f, 0.05f), new Vector3(w - 0.14f, 0.02f, d - 0.06f), m.wood);
                foreach (var x in new[] { -1f, 1f })
                    Shapes.Box(drawer, new Vector3(x * (w / 2 - 0.08f), -0.04f, 0.05f), new Vector3(0.02f, 0.14f, d - 0.06f), m.wood);
                Shapes.Ball(drawer, new Vector3(0, 0, d / 2 + 0.04f), Vector3.one * 0.05f, m.metal);
                Moves(drawer, drawer.localPosition + new Vector3(0, 0, 0.32f), Vector3.zero);
                break;
            }

            case ContainerKind.Fici:
            {
                Shapes.Cyl(root, new Vector3(0, 0.5f, 0), 0.62f, 1.0f, m.wood, default, true);
                Shapes.Cyl(root, new Vector3(0, 0.5f, 0), 0.68f, 0.18f, m.wood);
                foreach (var y in new[] { 0.15f, 0.85f }) Shapes.Cyl(root, new Vector3(0, y, 0), 0.66f, 0.05f, m.metal);
                Shapes.Cyl(root, new Vector3(0, 0.985f, 0), 0.54f, 0.02f, m.darkWood); // içi
                var lid = Pivot("Kapak", new Vector3(0, 1.01f, 0));
                Shapes.Cyl(lid, Vector3.zero, 0.6f, 0.04f, m.wood);
                Shapes.Box(lid, new Vector3(0, 0.03f, 0), new Vector3(0.4f, 0.03f, 0.06f), m.darkWood);
                Moves(lid, new Vector3(0.5f, 0.35f, 0.05f), new Vector3(0, 30f, 72f));
                break;
            }

            case ContainerKind.Odunluk:
            {
                // İki taş üstünde tahta yığını, üstünde küçük bir sundurma
                foreach (var x in new[] { -0.6f, 0.6f })
                {
                    Shapes.Box(root, new Vector3(x, 0.08f, 0), new Vector3(0.25f, 0.16f, 0.6f), m.metal);
                    Shapes.Box(root, new Vector3(x, 0.8f, -0.35f), new Vector3(0.08f, 1.6f, 0.08f), m.darkWood);
                }
                Shapes.Box(root, new Vector3(0, 1.62f, -0.1f), new Vector3(1.6f, 0.05f, 0.9f), m.darkWood, new Vector3(-12f, 0, 0));
                Shapes.Box(root, new Vector3(0, 0.25f, 0), new Vector3(1.4f, 0.3f, 0.6f), m.darkWood, default, true); // alt kısım (kalır)
                var stack = Pivot("Tahtalar", Vector3.zero);
                for (int i = 0; i < 6; i++)
                    Shapes.Box(stack, new Vector3(Random.Range(-0.05f, 0.05f), 0.45f + i * 0.07f, Random.Range(-0.08f, 0.08f)),
                        new Vector3(1.45f, 0.06f, 0.18f), m.wood, new Vector3(0, Random.Range(-4f, 4f), 0));
                c.hideOnOpen = stack.gameObject;
                break;
            }
        }

        // Bakınca kolay seçilsin diye bütün kabı saran görünmez alan
        var trigger = root.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = kind == ContainerKind.Dolap ? new Vector3(0, 0.95f, 0) : new Vector3(0, 0.5f, 0);
        trigger.size = kind == ContainerKind.Dolap ? new Vector3(1.1f, 1.9f, 0.7f) : kind == ContainerKind.Odunluk ? new Vector3(1.6f, 1.0f, 0.9f) : new Vector3(1.1f, 1.0f, 0.8f);

        // Fenerle bulunabilsin diye hafif parıltı (açılınca söner)
        float gy = kind == ContainerKind.Dolap ? 1.2f : 0.8f;
        c.glint = Shapes.PointLight(root, new Vector3(0, gy, 0.5f), kind == ContainerKind.KilitliSandik ? new Color(1f, 0.8f, 0.4f) : new Color(0.9f, 0.75f, 0.5f), 1.1f,
            kind == ContainerKind.KilitliSandik ? 0.3f : 0.15f); // çok hafif: fenerle yakından fark edilir

        c.moving = mov.ToArray();
        c.openPos = pos.ToArray();
        c.openEuler = eul.ToArray();
        return c;
    }
}
