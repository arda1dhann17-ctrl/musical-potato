using UnityEngine;

/// <summary>
/// Kayıp görevi: evin içinde bir ipucu var (Ayşe'nin duvar çizimleri, Mehmet'in günlüğü).
/// İpucu dedenin sayfasını verir ve kişinin saklandığı yeri gösterir (değirmenin ambarı, ahırın samanı).
/// Orayı açınca kişi kurtulur, meydanda belirir ve ev temizlenir. Açarken çıkan ses bir şeyi çağırır.
/// </summary>
public class RescueHouse : HouseEvent
{
    public enum Who { Ayse, Mehmet }
    public Who who;
    public EventSpot clue;     // evin içinde
    public EventSpot hideout;  // kişinin saklandığı yer (dışarıda)
    [Tooltip("Kurtarılınca verilen eşya (Mehmet: dedektör parçası).")]
    public bool givesDetectorPart;

    bool ClueFound => HasStep("ipucu");

    public override string SpotPrompt(EventSpot spot)
    {
        if (Solved) return "";
        if (spot == clue) return ClueFound ? Loc.T($"[E] {spot.Label} (tekrar bak)", $"[E] {spot.Label} (look again)") : "[E] " + spot.Label;
        if (spot == hideout)
            return ClueFound ? Loc.T($"[E] {spot.Label}: aç", $"[E] {spot.Label}: open") : spot.Label;
        return "";
    }

    public override void SpotUsed(EventSpot spot, PlayerController player)
    {
        if (Solved) return;
        if (spot == clue)
        {
            bool first = !ClueFound;
            MarkStep("ipucu");
            if (first) GiveLetter(false);
            GameHUD.Show(ClueText() + (first ? Loc.T("\n(Yanında dedenin bir sayfası vardı: [J] defter)", "\n(Grandfather's page was next to it: [J] journal)") : ""), 10f);
            return;
        }
        if (spot == hideout)
        {
            if (!ClueFound)
            {
                GameHUD.Show(who == Who.Ayse
                    ? Loc.T("Paslı, ağır bir kapak. Altında ne olduğunu bilmeden açmak istemiyorsun.", "A rusty, heavy hatch. You don't want to open it without knowing what's below.")
                    : Loc.T("Çürümüş bir saman yığını. Kötü kokuyor.", "A pile of rotten hay. It smells awful."), 3f);
                return;
            }
            Rescue(player);
        }
    }

    string ClueText()
    {
        if (who == Who.Ayse)
            return Loc.T("Duvara kömürle çizilmiş resimler: kanatları kırık bir değirmen, altında küçük bir kız... ve değirmenin etrafında dönen uzun, kollu gölgeler.\n\"Değirmenin altındaki ambar\" diye düşündün.",
                         "Charcoal drawings on the wall: a windmill with broken sails, a little girl beneath it... and long-armed shadows circling it.\n\"The cellar under the windmill,\" you think.");
        return Loc.T("Mehmet'in günlüğü: \"Ahırın arka köşesinde, samanın altındaki delikteyim. Üç kez vur, sesimi tanırsın. Işık yakma.\"",
                     "Mehmet's diary: \"I'm in the hole under the hay, in the back corner of the barn. Knock three times, you'll know my voice. No light.\"");
    }

    void Rescue(PlayerController player)
    {
        player.MakeNoise(30f, 3f);
        AudioManager.PlayAt("kapan", hideout.transform.position + Vector3.up, 0.8f, 30f, 0.6f);
        if (givesDetectorPart) GameManager.Instance.AddItem(ItemType.DedektorParcasi, 1);
        Solve();
        GameHUD.Show(who == Who.Ayse
            ? Loc.T("Ayşe! Karanlıkta titriyordu ama sağ. \"Deden gelecekti...\" dedi. Onu meydana gönderdin.\nAma bu gürültüyü bir şey duydu. Acele et!",
                    "Ayşe! Shaking in the dark, but alive. \"Your grandfather was coming...\" she said. You sent her to the square.\nBut something heard that noise. Hurry!")
            : Loc.T("Mehmet! Yıllardır o delikte saklanıyormuş. Sana dedenin yaptığı aletin bir parçasını verdi ve meydana koştu.\nSes çok uzağa gitti. Bir şey geliyor!",
                    "Mehmet! He has been hiding in that hole for years. He gave you a part of grandfather's device and ran to the square.\nThe noise carried far. Something is coming!"), 7f);
        SummonNearest(hideout.transform.position + (player.transform.position - hideout.transform.position).normalized * 12f, hideout.transform.position);
    }
}
