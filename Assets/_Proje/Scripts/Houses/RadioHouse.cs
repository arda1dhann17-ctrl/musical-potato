using UnityEngine;

/// <summary>
/// Muhtarın evi. Masadaki eski radyonun frekansını değiştir. Çoğu frekansta parazit ve yüksek ses var
/// (dışarıdan duyulur). Bir frekansta bir çocuk sesi kayıp ilanını okur: "Bilinmeyen"... Bu senin adın.
/// Ev temizlenir ama bu bir kurtuluş değil (kötü son).
/// </summary>
public class RadioHouse : HouseEvent
{
    public EventSpot radio;
    public int frequencies = 6;
    public int correct = 3;
    int current = -1;

    static readonly string[] StaticTr =
    {
        "Hışırtı... uzaktan bir çan sesi.",
        "Parazit... ve birinin nefes alışı.",
        "Hışırtı... \"...kara çamların arasında...\"",
        "Kulak tırmalayan bir uğultu!",
        "Hışırtı... ters okunan bir dua gibi bir şey.",
    };
    static readonly string[] StaticEn =
    {
        "Static... a distant bell.",
        "Interference... and someone breathing.",
        "Static... \"...among the black pines...\"",
        "An ear-splitting howl!",
        "Static... something like a prayer read backwards.",
    };

    public override string SpotPrompt(EventSpot spot)
    {
        if (Solved) return "";
        return current < 0 ? Loc.T("[E] Radyoyu aç", "[E] Turn on the radio")
                           : Loc.T($"[E] Frekansı çevir  ({88 + current * 3}.{current * 7 % 10} MHz)", $"[E] Turn the dial  ({88 + current * 3}.{current * 7 % 10} MHz)");
    }

    public override void SpotUsed(EventSpot spot, PlayerController player)
    {
        if (Solved) return;
        current = (current + 1) % frequencies;
        if (current == correct)
        {
            AudioManager.PlayAt("fisilti", spot.transform.position + Vector3.up, 0.9f, 12f, 1.25f);
            Solve();
            GameHUD.Show(Loc.T("Parazit kesildi. Bir çocuk sesi kayıp ilanlarını okuyor: \"...Ayşe... Mehmet... Elif... ve Bilinmeyen.\nBilinmeyen'i gören, ona eve dönmesini söylesin.\" Duvardaki ilana baktın. O fotoğraftaki çocuk sensin.",
                               "The static stopped. A child's voice reads the missing notices: \"...Ayşe... Mehmet... Elif... and the Unknown.\nWhoever sees the Unknown, tell them to come home.\" You look at the notice on the wall. The child in the photo is you."), 10f);
            return;
        }
        // Parazit: gürültülü, dışarıdan duyulur
        player.MakeNoise(16f, 1.5f);
        AudioManager.PlayAt(current % 3 == 0 ? "gerilim" : "fisilti", spot.transform.position + Vector3.up, 0.8f, 18f, Random.Range(0.6f, 1.6f));
        int i = Random.Range(0, StaticTr.Length);
        GameHUD.Show(Loc.En ? StaticEn[i] : StaticTr[i], 2.5f);
    }
}
