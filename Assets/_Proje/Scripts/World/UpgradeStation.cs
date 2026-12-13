using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public class ItemRequirement
{
    public ItemType item;
    public int count = 1;
}

/// <summary>
/// Erzak ve eşya bırakılarak onarılan köy noktası (kuyu, fener direği, ev, değirmen...).
/// Onarılınca ışıkları yanar ve çevresi canavarların giremediği güvenli bölge olur.
/// </summary>
public class UpgradeStation : MonoBehaviour, IInteractable
{
    public static readonly List<UpgradeStation> All = new List<UpgradeStation>();

    [Tooltip("Kayıt için benzersiz ad.")]
    public string id;
    public string displayName = "Ev";

    static readonly System.Collections.Generic.Dictionary<string, string> EnglishNames = new System.Collections.Generic.Dictionary<string, string>
    {
        { "kuyu", "Well" }, { "fener_meydan", "Square lamp" }, { "fener_guney", "South road lamp" },
        { "fener_sapel", "Chapel road lamp" }, { "ev_dogu", "Ruined house (east)" }, { "ev_bati", "Ruined house (west)" },
        { "degirmen", "Windmill" }, { "sapel", "Chapel bell" },
    };

    /// <summary>Seçili dile göre adı.</summary>
    public string DisplayName => Loc.En && id != null && EnglishNames.TryGetValue(id, out var en) ? en : displayName;
    public int requiredSupplies = 5;
    [Tooltip("Harcanan eşyalar (çivi, halat, tamir çantası...).")]
    public List<ItemRequirement> requiredItems = new List<ItemRequirement>();
    [Tooltip("Gerekli ama harcanmayan aletler (çekiç).")]
    public List<ItemType> requiredTools = new List<ItemType>();
    public int coinReward = 8;

    public GameObject brokenVisual;
    public GameObject fixedVisual;
    [Tooltip("Onarılınca açılan güvenli bölge (isteğe bağlı).")]
    public SafeZone safeZone;

    public int Deposited { get; private set; }
    public bool Done { get; private set; }
    readonly Dictionary<ItemType, int> given = new Dictionary<ItemType, int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Start() => RefreshVisuals();

    int Given(ItemType t) => given.TryGetValue(t, out var n) ? n : 0;

    public string Prompt
    {
        get
        {
            if (Done) return $"{DisplayName}  {Loc.T("(onarıldı)", "(repaired)")}";
            var sb = new StringBuilder(Loc.T($"[E] {DisplayName} onar   Erzak {Deposited}/{requiredSupplies}", $"[E] Repair {DisplayName}   Supplies {Deposited}/{requiredSupplies}"));
            foreach (var r in requiredItems) sb.Append($"   {ItemDB.Get(r.item).name} {Given(r.item)}/{r.count}");
            foreach (var t in requiredTools) sb.Append($"   {ItemDB.Get(t).name} {(GameManager.Instance.HasItem(t) ? Loc.T("var", "ok") : Loc.T("gerekli", "needed"))}");
            return sb.ToString();
        }
    }

    /// <summary>Eksik olanları okunabilir bir listeyle döndürür.</summary>
    public string MissingText()
    {
        var parts = new List<string>();
        if (Deposited < requiredSupplies) parts.Add($"{requiredSupplies - Deposited} {Loc.T("erzak", "supplies")}");
        foreach (var r in requiredItems)
            if (Given(r.item) < r.count) parts.Add($"{r.count - Given(r.item)} {ItemDB.Get(r.item).name}");
        foreach (var t in requiredTools)
            if (!GameManager.Instance.HasItem(t)) parts.Add(ItemDB.Get(t).name);
        return string.Join(", ", parts);
    }

    public void Interact(PlayerController player)
    {
        if (Done) return;
        var gm = GameManager.Instance;
        bool progressed = false;

        int got = gm.TakeSupplies(requiredSupplies - Deposited);
        if (got > 0) { Deposited += got; progressed = true; }

        foreach (var r in requiredItems)
        {
            int need = r.count - Given(r.item);
            int take = Mathf.Min(need, gm.ItemCount(r.item));
            if (take > 0)
            {
                gm.RemoveItem(r.item, take);
                given[r.item] = Given(r.item) + take;
                progressed = true;
            }
        }

        string missing = MissingText();
        if (string.IsNullOrEmpty(missing))
        {
            Complete(true);
            return;
        }

        if (progressed) AudioManager.Play2D("cekic", 0.5f, 1.2f);
        GameHUD.Show(Loc.T($"{DisplayName}: hâlâ eksik → {missing}", $"{DisplayName}: still missing → {missing}"), 3.5f);
    }

    void Complete(bool announce)
    {
        Done = true;
        RefreshVisuals();
        if (!announce) return;
        AudioManager.PlayAt("cekic", transform.position + Vector3.up, 1f, 25f);
        GameManager.Instance.UpgradeCompleted(this);
    }

    void RefreshVisuals()
    {
        if (brokenVisual) brokenVisual.SetActive(!Done);
        if (fixedVisual) fixedVisual.SetActive(Done);
        if (safeZone) safeZone.active = Done;
    }

    public StationSave ToSave()
    {
        var s = new StationSave { id = id, deposited = Deposited, done = Done };
        foreach (var kv in given)
            for (int i = 0; i < kv.Value; i++) s.itemsGiven.Add(kv.Key);
        return s;
    }

    public void FromSave(StationSave s)
    {
        Deposited = s.deposited;
        given.Clear();
        foreach (var t in s.itemsGiven) given[t] = Given(t) + 1;
        Done = s.done;
        RefreshVisuals();
    }
}
