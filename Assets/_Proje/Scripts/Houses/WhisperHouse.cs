using UnityEngine;

/// <summary>
/// Fısıltılı ev. İçeri girince kapı arkandan çarpar ve fısıltılar başlar.
/// Arka odalardan birinde gerçek fısıltı vardır: sürekli ve yaklaştıkça güçlenen bir ses.
/// Diğer odalardan ara ara kısa, tiz, yer değiştiren sahte fısıltılar gelir.
/// Doğru odadaki kutuyu açarsan fısıltılar susar ve ev temizlenir.
/// Yanlış kutuyu açarsan bir şey seni duyar ve kapıdan içeri gelir.
/// </summary>
public class WhisperHouse : HouseEvent
{
    public Container[] boxes = new Container[0];
    public int correct;
    public AudioSource realWhisper;

    bool entered;
    float fakeTimer = 3f, lineTimer = 6f;
    int lineIndex;

    static readonly string[] LinesTr = { "\"...buraya gel...\"", "\"...neden bu kadar geç kaldın...\"", "\"...burada... karanlıkta...\"", "\"...dedeni tanırdım...\"" };
    static readonly string[] LinesEn = { "\"...come here...\"", "\"...why are you so late...\"", "\"...here... in the dark...\"", "\"...I knew your grandfather...\"" };

    void Start()
    {
        foreach (var b in boxes)
            if (b != null) b.OnOpened += BoxOpened;
        if (realWhisper != null)
        {
            AudioManager.Setup3D(realWhisper, 9f);
            realWhisper.clip = AudioManager.Clip("fisilti");
            realWhisper.loop = true;
            realWhisper.volume = 0.75f;
            realWhisper.pitch = 0.85f;
            if (!Solved) realWhisper.Play();
        }
    }

    protected override void OnSolved()
    {
        if (realWhisper) realWhisper.Stop();
    }

    void Update()
    {
        if (Solved || Player == null || !GameFlow.IsPlaying) return;
        bool inside = PlayerInside;

        if (inside && !entered && (frontDoor == null || Vector3.Distance(Player.transform.position, frontDoor.transform.position) > 1.6f))
        {
            entered = true;
            if (frontDoor && frontDoor.isOpen) frontDoor.Slam();
            GameHUD.Show(Loc.T("Kapı arkandan çarparak kapandı... Odalardan fısıltılar geliyor.\nGerçek sesi bul.",
                               "The door slammed shut behind you... Whispers come from the rooms.\nFind the real voice."), 5f);
        }
        if (!inside) return;

        // Sahte fısıltılar: kısa, tiz, her seferinde başka bir yanlış odadan
        fakeTimer -= Time.deltaTime;
        if (fakeTimer <= 0f)
        {
            fakeTimer = Random.Range(4.5f, 8f);
            int i = Random.Range(0, boxes.Length);
            if (i == correct) i = (i + 1) % boxes.Length;
            if (boxes.Length > 1 && boxes[i] != null && !boxes[i].Opened)
                AudioManager.PlayAt("fisilti", boxes[i].transform.position + Vector3.up, 0.8f, 12f, Random.Range(1.3f, 1.5f));
        }

        lineTimer -= Time.deltaTime;
        if (lineTimer <= 0f)
        {
            lineTimer = Random.Range(9f, 14f);
            GameHUD.Toast(Loc.En ? LinesEn[lineIndex % LinesEn.Length] : LinesTr[lineIndex % LinesTr.Length]);
            lineIndex++;
        }
    }

    void BoxOpened(Container box)
    {
        if (Solved) return;
        if (System.Array.IndexOf(boxes, box) == correct)
        {
            Solve();
            GameHUD.Show(Loc.T("Fısıltılar birden sustu. Evin içi aydınlandı...", "The whispers suddenly stopped. The house filled with light..."), 4f);
            return;
        }

        // Yanlış kutu
        AudioManager.Play2D("cigilik", 0.7f, 0.9f);
        Player.Flicker(2.5f);
        Player.Shake(0.5f, 0.1f);
        GameHUD.Show(Loc.T("Kutudan buz gibi bir nefes yükseldi... Bu o ses değildi.\nBir şey seni duydu. Kaç ya da saklan!",
                           "An icy breath rose from the box... That was not the voice.\nSomething heard you. Run or hide!"), 5f);
        Monster nearest = null;
        float best = float.MaxValue;
        foreach (var m in Monster.All)
        {
            float d = Vector3.Distance(m.transform.position, transform.position);
            if (d < best) { best = d; nearest = m; }
        }
        if (nearest != null && frontDoor != null)
            nearest.Summon(frontDoor.transform.position + transform.forward * 5f, Player.transform.position);
    }
}
