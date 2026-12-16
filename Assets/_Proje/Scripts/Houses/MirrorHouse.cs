using UnityEngine;

/// <summary>
/// Elif'in evi. Aynaya bakınca arkanda biri belirir. Arkanı dönmeden (geri geri) evden çıkmalısın.
/// Dönersen yüzünü görürsün, pilin emilir ve kapının önünde uyanırsın (can gitmez). Çıkabilirsen ev temizlenir ama Elif kurtulmaz (kötü son).
/// </summary>
public class MirrorHouse : HouseEvent
{
    public EventSpot mirror;
    [Tooltip("Arkanda duran şeyin görüntüsü (aynada).")]
    public GameObject reflection;

    bool active;
    Vector3 stareDir;
    float breathTimer;

    protected override void Awake()
    {
        base.Awake();
        if (reflection) reflection.SetActive(false);
    }

    public override string SpotPrompt(EventSpot spot)
    {
        if (Solved || active) return "";
        return Loc.T("[E] Aynaya bak", "[E] Look into the mirror");
    }

    public override void SpotUsed(EventSpot spot, PlayerController player)
    {
        if (Solved || active) return;
        active = true;
        stareDir = Flat(player.transform.forward);
        breathTimer = 1.5f;
        if (reflection) reflection.SetActive(true);
        AudioManager.Play2D("gerilim", 0.6f, 0.7f);
        player.Shake(0.3f, 0.05f);
        GameHUD.Show(Loc.T("Aynada, tam arkanda biri duruyor. Uzun siyah saçlı bir kız.\nSAKIN ARKANI DÖNME. Geri geri yürüyerek evden çık.",
                           "In the mirror, someone stands right behind you. A girl with long black hair.\nDO NOT TURN AROUND. Walk backwards out of the house."), 8f);
    }

    void WakeOutside()
    {
        GameManager.Instance.TakeBattery(30f);
        if (frontDoor) frontDoor.Slam();
        var outside = Shapes.OnGround(OutsideFrontDoor(2.5f)) + Vector3.up * 0.1f;
        Player.Teleport(outside, transform.eulerAngles.y);
        GameHUD.Show(Loc.T("Elif'in yüzünü gördün... Kendini kapının önünde, titreyerek buldun. Fenerinin pili emildi.\nTekrar denemek için içeri gir ve aynaya bak. Bu sefer arkanı dönme.",
                           "You saw Elif's face... You found yourself shaking outside the door. Your flashlight battery was drained.\nGo back in and look into the mirror to try again. Don't turn around this time."), 7f);
    }

    static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward; }

    void Update()
    {
        if (!active || Solved || Player == null || !GameFlow.IsPlaying) return;

        // Fısıltı gibi nefes, hep tam arkandan
        breathTimer -= Time.deltaTime;
        if (breathTimer <= 0f)
        {
            breathTimer = Random.Range(2.5f, 4.5f);
            AudioManager.PlayAt("nefes", Player.transform.position - Flat(Player.transform.forward) * 0.8f + Vector3.up * 1.5f, 0.6f, 6f, 0.75f);
        }

        if (!PlayerInside)
        {
            active = false;
            if (reflection) reflection.SetActive(false);
            Solve();
            AudioManager.Play2D("fisilti", 0.5f, 0.6f);
            GameHUD.Show(Loc.T("Eşikte ayak sesleri durdu. İçeriden incecik bir ses: \"Beni burada bırakma...\"\nElif'i kurtaramadın. Deden de kurtaramamıştı.",
                               "The footsteps stopped at the threshold. A thin voice from inside: \"Don't leave me here...\"\nYou couldn't save Elif. Neither could your grandfather."), 8f);
            return;
        }

        // Arkanı döndün mü?
        if (Vector3.Dot(Flat(Player.transform.forward), stareDir) < -0.15f)
        {
            active = false;
            if (reflection) reflection.SetActive(false);
            // Can gitmez: yüzünü görürsün, pilin emilir ve kendini evin kapısının önünde bulursun. Tekrar deneyebilirsin.
            if (Jumpscare.Instance != null) Jumpscare.Instance.BeginGhost(Player.transform.position + Flat(Player.transform.forward) * 1.5f, WakeOutside);
            else WakeOutside();
        }
    }
}
