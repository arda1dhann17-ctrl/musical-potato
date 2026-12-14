using UnityEngine;

/// <summary>Masalarda duran kâğıtlar: [E] ile okunur. Köylülerin notları; çoğu ipucu verir.</summary>
public class ReadableNote : MonoBehaviour, IInteractable
{
    public int index;

    static readonly string[] Tr =
    {
        "Alışveriş listesi: un, gaz yağı, mum... MUM. Unutma. Mum yanarken yaklaşmıyorlar.",
        "Kapıyı kilitledim ama pencereden bakıyor. \"Bakmıyormuş gibi yap\" dedi annem.",
        "Muhtar yine gece toplantı yaptı. Bu sefer kimin gideceğini kimse söylemiyor.",
        "KOŞMA. Çiftlikteki şey koşanı duyuyor. Çömel ve bekle.",
        "Mezarlıktaki kadın... Ona bakarken kıpırdamıyor. Gözünü sakın ayırma.",
        "Ormanda annemin sesini duydum. Beni çağırıyordu. Annem üç yıl önce öldü.",
        "Tütsü hepsini kaçırıyor ama çok azımız kaldı.",
        "Kuyu kurudu. Kuyu onarılmadan kimse köyün dışına çıkmasın.",
        "Fener direklerini yakın. Işık onları sadece bekletir ama bu da bir şeydir.",
        "Dedenin defterinden yırtılmış bir köşe: \"...yedi sayfa, yedi ev...\"",
        "Çocuklar yine o şarkıyı söylüyor: \"Kara çam, kara çam, kimi aldın bu akşam...\"",
        "Ahırdan hayvan sesleri geliyor. Ama ahırda bir tane bile hayvan kalmadı.",
        "Evden çıkmadan önce kapıyı dinle. Ayak sesi varsa bekle ya da arka kapıyı kullan.",
    };
    static readonly string[] En =
    {
        "Shopping list: flour, lamp oil, candles... CANDLES. Don't forget. They don't come close while a candle burns.",
        "I locked the door but it watches through the window. \"Pretend you don't see it,\" mother said.",
        "The headman held another meeting at night. This time nobody says who will go.",
        "DON'T RUN. The thing on the farm hears runners. Crouch and wait.",
        "The woman in the graveyard... She doesn't move while you look at her. Never take your eyes off her.",
        "I heard my mother's voice in the forest. She was calling me. My mother died three years ago.",
        "Incense drives them all away, but we have very little left.",
        "The well has dried up. Nobody leaves the village until the well is repaired.",
        "Light the lamp posts. Light only makes them wait, but that is something.",
        "A torn corner from grandfather's notebook: \"...seven pages, seven houses...\"",
        "The children are singing that song again: \"Black pine, black pine, whom did you take tonight...\"",
        "Animal noises come from the barn. But there isn't a single animal left in it.",
        "Before leaving a house, listen at the door. If you hear footsteps, wait or use the back door.",
    };

    public static int Count => Tr.Length;

    public string Prompt => Loc.T("[E] Notu oku", "[E] Read the note");

    public void Interact(PlayerController player)
    {
        int i = Mathf.Abs(index) % Tr.Length;
        AudioManager.Play2D("tik", 0.3f, 1.4f);
        GameHUD.Show("<i>" + (Loc.En ? En[i] : Tr[i]) + "</i>", 8f);
    }
}
