using UnityEngine;

/// <summary>
/// Cinli ev. Evde görünmeyen bir şey var; ışıklar titrer, kapı kendi kendine çarpar.
/// Dört yerden (ocak, beşik, ayna, sandık) birinde saklanıyor. Dedektör yaklaştıkça hızlı tıklar.
/// Doğru yerde tütsü yakınca ev temizlenir. Yanlış yerde tütsü yakarsan fenerin pili emilir.
/// </summary>
public class HauntedHouse : HouseEvent
{
    public EventSpot[] spots = new EventSpot[0];
    public int correct;

    /// <summary>Dedektörün gösterdiği güç (0..1). Dedektör yoksa ya da evin dışındaysan -1.</summary>
    public static float DetectorReading = -1f;

    bool warned;
    float eventTimer = 8f, beepTimer;

    protected override void OnDisable()
    {
        base.OnDisable();
        DetectorReading = -1f;
    }

    public override string SpotPrompt(EventSpot spot)
    {
        if (Solved) return "";
        bool has = GameManager.Instance.HasItem(ItemType.Tutsu);
        return has ? Loc.T($"[E] {spot.Label}: tütsü yak", $"[E] {spot.Label}: burn incense")
                   : Loc.T($"{spot.Label}  (tütsü gerekir)", $"{spot.Label}  (needs incense)");
    }

    public override void SpotUsed(EventSpot spot, PlayerController player)
    {
        if (Solved) return;
        var gm = GameManager.Instance;
        if (!gm.RemoveItem(ItemType.Tutsu))
        {
            GameHUD.Show(Loc.T("Burada bir şey var gibi... Ama elinde tütsü yok.", "Something feels wrong here... But you have no incense."), 3f);
            return;
        }
        if (System.Array.IndexOf(spots, spot) == correct)
        {
            AudioManager.PlayAt("cigilik", spot.transform.position + Vector3.up, 0.8f, 20f, 0.6f);
            player.Shake(0.6f, 0.1f);
            Solve();
            GameHUD.Show(Loc.T($"Duman {spot.Label.ToLower()} içine çekildi... Uzun bir çığlık, sonra sessizlik. Cin gitti.",
                               $"The smoke was sucked into the {spot.Label.ToLower()}... A long scream, then silence. The jinn is gone."), 5f);
            return;
        }
        gm.TakeBattery(25f);
        player.Flicker(3f);
        player.Shake(0.4f, 0.08f);
        AudioManager.Play2D("fisilti", 0.8f, 1.6f);
        GameHUD.Show(Loc.T("Duman boşa savruldu. Arkandan kıkırdayan bir ses... Fenerinin pili emildi!",
                           "The smoke drifted away for nothing. Giggling behind you... Your battery was drained!"), 4f);
    }

    void Update()
    {
        DetectorReading = -1f;
        if (Solved || Player == null || !GameFlow.IsPlaying) return;
        if (!PlayerInside) return;
        var gm = GameManager.Instance;
        bool detector = gm.HasItem(ItemType.Dedektor);

        if (!warned)
        {
            warned = true;
            GameHUD.Show(detector
                ? Loc.T("Dedektör tıklamaya başladı. Tıklamalar hızlandıkça yaklaşıyorsun. Doğru yerde tütsü yak.",
                        "The detector started clicking. The faster it clicks, the closer you are. Burn incense in the right spot.")
                : Loc.T("Burada görünmeyen bir şey var. Nerede saklandığını bulmak için dedenin dedektörü lazım.\n(Üç parçası köyde bir yerlerde.)",
                        "Something invisible is in here. You need grandfather's detector to find where it hides.\n(Its three parts are somewhere in the village.)"), 6f);
        }

        if (detector && correct >= 0 && correct < spots.Length && spots[correct] != null)
        {
            float d = Vector3.Distance(Player.transform.position, spots[correct].transform.position);
            DetectorReading = Mathf.Clamp01(1f - (d - 0.8f) / 7f);
            beepTimer -= Time.deltaTime;
            if (beepTimer <= 0f)
            {
                beepTimer = Mathf.Lerp(1.3f, 0.12f, DetectorReading);
                AudioManager.Play2D("tik", 0.35f, 1.6f + DetectorReading * 0.8f);
            }
        }

        // Rastgele cin olayları
        eventTimer -= Time.deltaTime;
        if (eventTimer > 0f) return;
        eventTimer = Random.Range(9f, 18f);
        switch (Random.Range(0, 3))
        {
            case 0:
                Player.Flicker(1.5f);
                break;
            case 1:
                if (frontDoor && frontDoor.isOpen && Vector3.Distance(Player.transform.position, frontDoor.transform.position) > 2f) frontDoor.Slam();
                else AudioManager.PlayAt("tik", transform.position + Vector3.up * 2.5f, 0.7f, 12f, 0.4f);
                break;
            default:
                AudioManager.PlayAt("fisilti", transform.TransformPoint(boundsCenter + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f))), 0.7f, 10f, 1.4f);
                break;
        }
    }
}
