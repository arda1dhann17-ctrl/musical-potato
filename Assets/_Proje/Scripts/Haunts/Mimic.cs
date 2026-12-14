using UnityEngine;

/// <summary>
/// Ormandaki taklitçi. Tanıdık sesleri taklit ederek seni ormanın derinine çağırır
/// (ölü deden, zaten kurtardığın Ayşe...). Sesin geldiği yere gidersen ortaya çıkar ve saldırır.
/// Ortaya çıktığı an ya da sesin geldiği yere fenerini tutarsan ışıktan kaçar.
/// </summary>
public class Mimic : RegionHaunt
{
    public float revealDistance = 4f;
    Vector3 lureSpot;
    bool luring, revealed;
    float timer = 20f, voiceTimer, revealTimer;
    int lineIndex;

    static readonly string[] LinesTr = { "\"Evlat... buraya gel...\"", "\"Yardım edin! Ben Ayşe!\"", "\"Kimse yok mu... ayağım sıkıştı...\"", "\"Buradayım... fenerini kapat...\"" };
    static readonly string[] LinesEn = { "\"Child... come here...\"", "\"Help! It's me, Ayşe!\"", "\"Is anyone there... my foot is stuck...\"", "\"I'm here... turn off your light...\"" };

    void Start()
    {
        if (body) body.SetActive(false);
    }

    void Update()
    {
        if (!Active) return;
        var p = Player;
        if (Repelled || !PlayerInRegion())
        {
            if (luring) StopLure();
            return;
        }

        if (!luring)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) StartLure();
            return;
        }

        float dist = Vector3.Distance(p.transform.position, lureSpot);
        bool lit = p.LightScares && p.IsLighting(lureSpot + Vector3.up * 1.4f);

        if (!revealed)
        {
            voiceTimer -= Time.deltaTime;
            if (voiceTimer <= 0f)
            {
                voiceTimer = Random.Range(3f, 5f);
                AudioManager.PlayAt("fisilti", lureSpot + Vector3.up * 1.5f, 1f, 30f, Random.Range(0.9f, 1.1f));
                GameHUD.Toast(Loc.En ? LinesEn[lineIndex % LinesEn.Length] : LinesTr[lineIndex % LinesTr.Length], 3f);
                lineIndex++;
            }
            if (lit && dist < 15f) { Flee(); return; }
            if (dist < revealDistance)
            {
                revealed = true;
                revealTimer = 0.7f;
                transform.position = lureSpot;
                Face(p.transform.position, 100f);
                if (body) body.SetActive(true);
                AudioManager.PlayAt("hirlama", lureSpot + Vector3.up, 1f, 25f, 1.3f);
            }
            timer -= Time.deltaTime;
            if (timer <= 0f) StopLure();
            return;
        }

        // Ortaya çıktı: ışık tutmak için çok kısa bir an
        Face(p.transform.position, 20f);
        if (lit) { Flee(); return; }
        revealTimer -= Time.deltaTime;
        if (revealTimer <= 0f)
        {
            StopLure();
            Catch();
            GameHUD.Show(Loc.T("Taklitçi! Tanıdık sesleri taklit ediyor. Ormanda seni çağıran sese gitme... ya da önce ışık tut.",
                               "The mimic! It imitates familiar voices. Don't follow voices in the forest... or shine your light first."), 6f);
        }
    }

    void StartLure()
    {
        var p = Player;
        luring = true;
        revealed = false;
        timer = 30f;
        voiceTimer = 0.5f;
        // Oyuncunun önüne ya da yanına, 14-20 m ötede, bölgenin içinde
        var dir = Quaternion.Euler(0, Random.Range(-70f, 70f), 0) * Flat(p.transform.forward).normalized;
        var spot = p.transform.position + dir * Random.Range(14f, 20f);
        if (Flat(spot - center).magnitude > radius) spot = center + Flat(spot - center).normalized * radius * 0.9f;
        lureSpot = Shapes.OnGround(spot);
    }

    void StopLure()
    {
        luring = false;
        revealed = false;
        timer = Random.Range(35f, 70f);
        if (body) body.SetActive(false);
    }

    void Flee()
    {
        StopLure();
        if (body) body.SetActive(true);
        AudioManager.PlayAt("cigilik", lureSpot + Vector3.up, 0.8f, 30f, 1.4f);
        GameHUD.Show(Loc.T("Işık bir şeye çarptı: senin sesini taklit eden kamburlu bir gölge! Çığlık atıp ağaçların arasına kaçtı.",
                           "Your light hit something: a hunched shadow mimicking voices! It screamed and fled into the trees."), 5f);
        repelledUntil = Time.time + 45f;
        Invoke(nameof(HideBody), 0.6f);
    }

    void HideBody() { if (body) body.SetActive(false); }

    public override void Repel(float seconds = 40f)
    {
        StopLure();
        base.Repel(seconds);
    }
}
