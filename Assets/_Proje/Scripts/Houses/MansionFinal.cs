using UnityEngine;

/// <summary>
/// Dedenin konağı ve final. Kapı yedi sayfayla açılır. İçeride dedenin son notu ve kürsüde ahit defteri var.
/// Defteri yakınca (1 kibrit) bütün canavarlar konağa gelir; gün doğana kadar dayanmalısın.
/// Gün doğunca oyun biter (zafer).
/// </summary>
public class MansionFinal : MonoBehaviour, ISpotOwner
{
    public static MansionFinal Instance { get; private set; }
    /// <summary>Kuşatmada gün doğana kalan saniye (kuşatma yoksa -1).</summary>
    public static float SiegeRemaining = -1f;

    public Vector3 boundsCenter, boundsHalf;
    public EventSpot note, ledger;
    public Light fireLight;
    public float siegeSeconds = 120f;
    public float summonEvery = 18f;

    bool greeted, burned, done;
    float summonTimer, endTimer;

    PlayerController Player => GameFlow.Instance != null ? GameFlow.Instance.player : null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; SiegeRemaining = -1f; }

    void Awake()
    {
        Instance = this;
        SiegeRemaining = -1f;
        if (fireLight) fireLight.enabled = false;
    }

    bool Contains(Vector3 p)
    {
        var l = transform.InverseTransformPoint(p) - boundsCenter;
        return Mathf.Abs(l.x) <= boundsHalf.x && Mathf.Abs(l.y) <= boundsHalf.y && Mathf.Abs(l.z) <= boundsHalf.z;
    }

    public string SpotPrompt(EventSpot spot)
    {
        if (spot == note) return Loc.T("[E] Dedenin son notunu oku", "[E] Read grandfather's last note");
        if (spot == ledger)
        {
            if (burned) return "";
            return GameManager.Instance.HasItem(ItemType.Kibrit)
                ? Loc.T("[E] Ahit defterini yak  (1 kibrit)", "[E] Burn the pact ledger  (1 match)")
                : Loc.T("Ahit defteri  (yakmak için kibrit gerekir)", "The pact ledger  (needs a match to burn)");
        }
        return "";
    }

    public void SpotUsed(EventSpot spot, PlayerController player)
    {
        if (spot == note)
        {
            GameHUD.Show(Loc.T("\"Evlat, buraya kadar geldiysen her şeyi biliyorsun. Kürsüdeki defter ahdin kendisi.\nOnu yak. Yaktığın an hepsi buraya gelecek. Mumlarını yak, tütsünü hazırla, kapıyı tut.\nGün doğana kadar dayan. Gün doğmadan... bitmez.\"",
                               "\"Child, if you made it here, you know everything. The book on the lectern is the pact itself.\nBurn it. The moment you do, they will all come here. Light your candles, ready your incense, hold the door.\nSurvive until dawn. Before the sun rises... it isn't over.\""), 14f);
            return;
        }
        if (spot == ledger && !burned)
        {
            var gm = GameManager.Instance;
            if (!gm.RemoveItem(ItemType.Kibrit))
            {
                GameHUD.Show(Loc.T("Defteri yakmak için kibrit lazım.", "You need a match to burn the ledger."), 3f);
                return;
            }
            StartSiege(player);
        }
    }

    void StartSiege(PlayerController player)
    {
        burned = true;
        SiegeRemaining = siegeSeconds;
        summonTimer = 2f;
        if (fireLight) fireLight.enabled = true;
        if (ledger) ledger.gameObject.SetActive(false);
        AudioManager.Play2D("cigilik", 0.9f, 0.6f);
        AudioManager.Play2D("gerilim", 0.9f, 0.7f);
        player.Shake(1.2f, 0.12f);
        player.Flicker(2f);
        foreach (var m in Monster.All) m.chaseSpeed += 0.3f;
        GameHUD.Show(Loc.T("Defter alev aldı. Köyün her yanından aynı anda çığlıklar yükseldi...\nHEPSİ GELİYOR. Gün doğana kadar dayan!",
                           "The ledger caught fire. Screams rose from every corner of the village at once...\nTHEY ARE ALL COMING. Survive until dawn!"), 7f);
    }

    void Update()
    {
        var p = Player;
        if (p == null) return;

        if (!greeted && GameFlow.IsPlaying && Contains(p.transform.position))
        {
            greeted = true;
            GameHUD.Show(Loc.T("Konağın içi buz gibi. Arka duvardaki masada dedenin el yazısıyla bir not var.",
                               "The mansion is ice cold. On the desk by the back wall there is a note in grandfather's handwriting."), 5f);
        }

        if (!burned || done) return;

        if (SiegeRemaining <= 0f)
        {
            endTimer += Time.unscaledDeltaTime;
            if (endTimer > 4f && GameFlow.IsPlaying) { done = true; GameFlow.Instance.Victory(); }
            return;
        }
        if (!GameFlow.IsPlaying || Time.deltaTime <= 0f) return;

        SiegeRemaining -= Time.deltaTime;
        if (Atmosphere.Instance != null) Atmosphere.Instance.SetDawn(Mathf.Clamp01(1f - SiegeRemaining / siegeSeconds));

        // Canavarlar sürekli konağın ve oyuncunun çevresine çağrılır
        summonTimer -= Time.deltaTime;
        if (summonTimer <= 0f)
        {
            summonTimer = summonEvery;
            int i = 0;
            foreach (var m in Monster.All)
            {
                if (m.IsChasing) { i++; continue; }
                float a = (i * 137f + Random.Range(0f, 60f)) * Mathf.Deg2Rad;
                var at = p.transform.position + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Random.Range(22f, 30f);
                if (SafeZone.At(at, 2f) == null) m.Summon(at, p.transform.position);
                i++;
            }
            AudioManager.PlayAt("hirlama", p.transform.position + Random.onUnitSphere * 25f, 0.9f, 60f, Random.Range(0.6f, 0.8f));
        }

        if (SiegeRemaining <= 0f)
        {
            SiegeRemaining = 0f;
            foreach (var m in Monster.All) { m.RetreatFar(); m.TeleportFar(); }
            foreach (var h in RegionHaunt.All) h.Repel(9999f);
            AudioManager.Play2D("zil", 0.8f, 0.9f);
            GameHUD.Show(Loc.T("Ufukta ilk ışık... Çığlıklar birer birer sustu. Gün doğdu.", "The first light on the horizon... The screams fell silent one by one. Dawn has come."), 5f);
        }
    }
}
