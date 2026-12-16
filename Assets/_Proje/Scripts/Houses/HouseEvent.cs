using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Girilebilen özel evlerin ortak tabanı. Her evin kendi olayı vardır; olay çözülünce ev "temizlenir":
/// içi ışıklanır, güvenli bölge olur (canavar giremez, fener şarj olur) ve köy biraz canlanır.
/// </summary>
public abstract class HouseEvent : MonoBehaviour, ISpotOwner
{
    public static readonly List<HouseEvent> All = new List<HouseEvent>();

    [Tooltip("Kayıt için benzersiz ad.")]
    public string id;
    public string titleTr, titleEn;
    [Tooltip("Evin iç hacmi (yerel): merkez ve yarı boyutlar.")]
    public Vector3 boundsCenter, boundsHalf;
    public Door frontDoor;
    public SafeZone safeZone;
    [Tooltip("Ev temizlenince yanan ışıklar.")]
    public Light[] solvedLights = new Light[0];
    public int coinReward = 6;
    [Tooltip("Bu evde bulunan dedenin mektup sayfası (-1: yok). Ev temizlenince verilir (önce verilmediyse).")]
    public int letterPage = -1;
    [Tooltip("Ev temizlenince ortaya çıkan şeyler (ör. kurtarılan kişi meydanda belirir).")]
    public GameObject[] showWhenSolved = new GameObject[0];

    [Header("Görev zinciri")]
    [Tooltip("Görev sırası (1 = ilk ev).")]
    public int questOrder;
    [Tooltip("Bu ev açılmadan önce onarılması gereken yerin id'si (ör. kuyu).")]
    public string requiredStation;
    [Tooltip("Bu ev açılmadan önce temizlenmesi gereken ev.")]
    public HouseEvent previous;

    public bool Solved { get; private set; }

    public UpgradeStation RequiredStation => string.IsNullOrEmpty(requiredStation) ? null : UpgradeStation.All.Find(x => x.id == requiredStation);

    /// <summary>Görev zincirinde sırası geldi mi (kapısındaki tahtalar sökülür).</summary>
    public bool Unlocked
    {
        get
        {
            var st = RequiredStation;
            return (st == null || st.Done) && (previous == null || previous.Solved);
        }
    }

    /// <summary>Kapı neden açılmıyor (oyuncuya gösterilir).</summary>
    public string LockReason
    {
        get
        {
            if (previous != null && !previous.Solved)
                return Loc.T($"Kapıya tahtalar çakılmış. Önce {previous.Title.ToLower()} temizlenmeli.", $"The door is boarded up. First, {previous.Title.ToLower()} must be cleansed.");
            var st = RequiredStation;
            if (st != null && !st.Done)
                return Loc.T($"Kapıya tahtalar çakılmış. Önce {st.DisplayName} onarılmalı.", $"The door is boarded up. First, repair: {st.DisplayName}.");
            return "";
        }
    }

    public string Title => Loc.T(titleTr, titleEn);
    protected PlayerController Player => GameFlow.Instance != null ? GameFlow.Instance.player : null;
    protected bool PlayerInside => Player != null && Contains(Player.transform.position);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    protected virtual void OnEnable() => All.Add(this);
    protected virtual void OnDisable() => All.Remove(this);

    protected virtual void Awake()
    {
        if (safeZone) safeZone.active = false;
        foreach (var l in solvedLights) if (l) l.enabled = false;
        foreach (var g in showWhenSolved) if (g) g.SetActive(false);
    }

    // ---------- Olay noktaları ve ara adımlar ----------

    /// <summary>Evin bir olay noktasına (EventSpot) bakınca gösterilen yazı.</summary>
    public virtual string SpotPrompt(EventSpot spot) => "[E] " + spot.Label;

    /// <summary>Oyuncu bir olay noktasıyla etkileşti.</summary>
    public virtual void SpotUsed(EventSpot spot, PlayerController player) { }

    /// <summary>Kayıttan yüklerken ara adımları geri getirmek için (ör. ipucu bulundu mu).</summary>
    public virtual void RestoreProgress() { }

    /// <summary>Görevin bir ara adımı kayda geçer: "id_adım".</summary>
    protected void MarkStep(string step) => GameManager.Instance.MarkCollected(id + "_" + step);
    protected bool HasStep(string step) => GameManager.Instance != null && GameManager.Instance.IsCollected(id + "_" + step);

    /// <summary>Bu evin mektup sayfasını ver (zaten bulunduysa bir şey olmaz).</summary>
    protected void GiveLetter(bool openJournal = true)
    {
        var gm = GameManager.Instance;
        if (letterPage >= 0 && gm != null && !gm.HasLetter(letterPage)) gm.FoundLetter(letterPage, openJournal);
    }

    /// <summary>En yakın canavarı bir noktaya çağırır: oraya gelir ve çevrede arar.</summary>
    protected void SummonNearest(Vector3 at, Vector3 searchAround)
    {
        Monster nearest = null;
        float best = float.MaxValue;
        foreach (var m in Monster.All)
        {
            float d = Vector3.Distance(m.transform.position, at);
            if (d < best) { best = d; nearest = m; }
        }
        if (nearest != null) nearest.Summon(at, searchAround);
    }

    /// <summary>Ön kapının dışında, kapıdan birkaç metre ötede bir nokta.</summary>
    protected Vector3 OutsideFrontDoor(float meters) =>
        (frontDoor ? frontDoor.transform.position : transform.position) + transform.forward * meters;

    public bool Contains(Vector3 p)
    {
        var l = transform.InverseTransformPoint(p) - boundsCenter;
        return Mathf.Abs(l.x) <= boundsHalf.x && Mathf.Abs(l.y) <= boundsHalf.y && Mathf.Abs(l.z) <= boundsHalf.z;
    }

    /// <summary>Olay çözüldü: ev temizlenir.</summary>
    protected void Solve()
    {
        if (Solved) return;
        ApplySolved();
        GameManager.Instance.MarkCollected(id);
        GameManager.Instance.HouseSolved(this);
        GiveLetter(false);
    }

    /// <summary>Kayıttan yüklerken: sessizce temizlenmiş hale getir.</summary>
    public void RestoreSolved() => ApplySolved();

    void ApplySolved()
    {
        Solved = true;
        if (safeZone) safeZone.active = true;
        foreach (var l in solvedLights) if (l) l.enabled = true;
        foreach (var g in showWhenSolved) if (g) g.SetActive(true);
        OnSolved();
    }

    protected virtual void OnSolved() { }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.6f, 0.3f, 1f, 0.5f);
        Gizmos.DrawWireCube(boundsCenter, boundsHalf * 2f);
    }
}
