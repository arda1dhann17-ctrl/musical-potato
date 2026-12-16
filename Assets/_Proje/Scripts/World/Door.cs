using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Açılıp kapanan ev kapısı. Kilitliyse anahtar ya da maymuncuk ister.
/// Canavar kapalı kapıya bir süre yüklenirse kapıyı kırıp açar.
/// </summary>
public class Door : MonoBehaviour, IInteractable
{
    public static readonly List<Door> All = new List<Door>();

    [Tooltip("Kayıt için benzersiz ad (kilit açıldı mı).")]
    public string id;
    [Tooltip("Dönen kapı kanadı (menteşe noktası).")]
    public Transform panel;
    [Tooltip("Açıkken kanadın Y açısı (içeri doğru açılır).")]
    public float openAngle = 100f;
    public bool locked;
    [Tooltip("0'dan büyükse: kilit anahtarla değil, bu kadar mektup sayfası bulununca açılır (dedenin konağı).")]
    public int requiredLetters;
    public bool isOpen;
    [Tooltip("Görev zinciri: bu ev açılmadan kapı tahtalı kalır.")]
    public HouseEvent gate;
    [Tooltip("Görev zinciri: bu onarım bitmeden kapı açılmaz (ör. konak için değirmen).")]
    public string requiredStation;
    [Tooltip("Kapıya çakılı tahtalar (kilit açılınca gizlenir).")]
    public GameObject boards;

    bool GateLocked => (gate != null && !gate.Unlocked) || StationMissing != null;
    UpgradeStation StationMissing
    {
        get
        {
            if (string.IsNullOrEmpty(requiredStation)) return null;
            var st = UpgradeStation.All.Find(x => x.id == requiredStation);
            return st != null && !st.Done ? st : null;
        }
    }

    float angle, monsterPush;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Start()
    {
        angle = isOpen ? openAngle : 0f;
        Apply();
    }

    public string Prompt
    {
        get
        {
            if (GateLocked) return Loc.T("[E] Tahtalarla çakılmış kapı", "[E] Boarded-up door");
            if (locked && requiredLetters > 0)
                return Loc.T($"[E] Mühürlü kapı  (dedenin mektup sayfaları {GameManager.Instance.LetterCount}/{requiredLetters})",
                             $"[E] Sealed door  (grandfather's letter pages {GameManager.Instance.LetterCount}/{requiredLetters})");
            if (locked) return Loc.T("[E] Kilitli kapı  (anahtar ya da maymuncuk gerekir)", "[E] Locked door  (needs a key or a lockpick)");
            return isOpen ? Loc.T("[E] Kapıyı kapat", "[E] Close the door") : Loc.T("[E] Kapıyı aç", "[E] Open the door");
        }
    }

    public void Interact(PlayerController player)
    {
        var gm = GameManager.Instance;
        if (GateLocked)
        {
            AudioManager.Play2D("tik", 0.5f, 0.5f);
            var st = StationMissing;
            GameHUD.Show(gate != null && !gate.Unlocked ? gate.LockReason
                : Loc.T($"Kapıya tahtalar çakılmış. Önce {st.DisplayName} onarılmalı.", $"The door is boarded up. First, repair: {st.DisplayName}."), 4f);
            return;
        }
        if (locked && requiredLetters > 0)
        {
            if (gm.LetterCount < requiredLetters)
            {
                AudioManager.Play2D("fisilti", 0.4f, 0.6f);
                GameHUD.Show(Loc.T($"Kapı kıpırdamıyor. Üstünde dedenin el yazısı: \"Yedi sayfayı getir.\" ({gm.LetterCount}/{requiredLetters})",
                                   $"The door won't budge. In grandfather's handwriting: \"Bring the seven pages.\" ({gm.LetterCount}/{requiredLetters})"), 4f);
                return;
            }
            GameHUD.Show(Loc.T("Sayfalar ellerinde ısındı... Mühür çözüldü.", "The pages grew warm in your hands... The seal is broken."), 4f);
            Unlock(true);
        }
        else if (locked)
        {
            if (gm.HasItem(ItemType.Anahtar))
            {
                gm.RemoveItem(ItemType.Anahtar);
                GameHUD.Show(Loc.T("Anahtar kilidi çevirdi. Kapı açıldı.", "The key turned the lock. The door is open."), 2.5f);
            }
            else if (gm.HasItem(ItemType.Maymuncuk))
            {
                gm.RemoveItem(ItemType.Maymuncuk);
                player.MakeNoise(28f, 2f);
                AudioManager.PlayAt("kapan", transform.position + Vector3.up, 0.6f, 30f);
                GameHUD.Show(Loc.T("Kilidi zorla açtın... Bu ses uzaktan duyulur!", "You forced the lock... That noise carries far!"), 2.5f);
            }
            else
            {
                AudioManager.Play2D("tik", 0.5f, 0.5f);
                GameHUD.Show(Loc.T("Kapı kilitli. Bir anahtar bul ya da dükkândan maymuncuk al.", "The door is locked. Find a key or buy a lockpick at the shop."), 3f);
                return;
            }
            Unlock(true);
        }
        isOpen = !isOpen;
        AudioManager.PlayAt("tik", transform.position + Vector3.up, 0.6f, 12f, isOpen ? 0.55f : 0.45f);
        player.MakeNoise(5f, 0.5f);
    }

    public void Unlock(bool save)
    {
        locked = false;
        if (save && !string.IsNullOrEmpty(id)) GameManager.Instance.MarkCollected(id);
    }

    /// <summary>Kapı birden çarparak kapanır (ev olayları için).</summary>
    public void Slam()
    {
        isOpen = false;
        angle = 0f;
        Apply();
        AudioManager.PlayAt("kapan", transform.position + Vector3.up, 1f, 25f, 0.7f);
    }

    /// <summary>Canavar kapıya yüklendi. Bir süre sonra kapıyı kırıp açar.</summary>
    public void MonsterPush(float dt)
    {
        if (isOpen || requiredLetters > 0 || GateLocked) return;
        if (monsterPush <= 0f) AudioManager.PlayAt("cekic", transform.position + Vector3.up, 0.9f, 30f, 0.5f);
        monsterPush += dt;
        if (monsterPush < 1.5f) return;
        monsterPush = 0f;
        locked = false;
        isOpen = true;
        angle = openAngle;
        Apply();
        AudioManager.PlayAt("cekic", transform.position + Vector3.up, 1f, 40f, 0.35f);
        var p = GameFlow.Instance != null ? GameFlow.Instance.player : null;
        if (p != null && Vector3.Distance(p.transform.position, transform.position) < 15f) p.Shake(0.4f, 0.08f);
    }

    void Update()
    {
        if (boards != null && boards.activeSelf == !GateLocked) boards.SetActive(GateLocked);
        if (monsterPush > 0f) monsterPush = Mathf.Max(0f, monsterPush - Time.deltaTime * 0.3f);
        float target = isOpen ? openAngle : 0f;
        if (Mathf.Approximately(angle, target)) return;
        angle = Mathf.MoveTowards(angle, target, 220f * Time.deltaTime);
        Apply();
    }

    void Apply()
    {
        if (panel) panel.localRotation = Quaternion.Euler(0f, angle, 0f);
    }
}
