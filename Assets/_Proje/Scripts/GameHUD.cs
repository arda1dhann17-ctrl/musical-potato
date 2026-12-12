using UnityEngine;

/// <summary>
/// Basit ekran yazıları. Ek paket gerektirmesin diye OnGUI kullanır;
/// ileride Unity UI ile değiştirilebilir.
/// </summary>
public class GameHUD : MonoBehaviour
{
    static GameHUD instance;

    PlayerController player;
    string message;
    float messageUntil;
    float flashUntil;
    GUIStyle style, bigStyle;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        Show("WASD: yürü · Shift: koş · Fare: bak · E: etkileşim · F: fener\n" +
             "Erzak topla, köydeki yıkık yerleri onar. Hayaletlere fenerini tut.", 10f);
    }

    public static void Show(string text, float seconds)
    {
        if (instance == null) return;
        instance.message = text;
        instance.messageUntil = Time.time + seconds;
    }

    public static void Flash()
    {
        if (instance != null) instance.flashUntil = Time.time + 0.5f;
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.UpperLeft };
            style.normal.textColor = new Color(0.9f, 0.88f, 0.8f);
            bigStyle = new GUIStyle(style) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
        }

        float w = Screen.width, h = Screen.height;

        // Korkutma anında ekran kararıp kızarır.
        if (Time.time < flashUntil)
        {
            float a = (flashUntil - Time.time) / 0.5f;
            GUI.color = new Color(0.5f, 0f, 0f, 0.7f * a);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        var gm = GameManager.Instance;
        if (gm != null)
        {
            GUI.Label(new Rect(20, 20, 400, 30), $"Erzak: {gm.Supplies}", style);
            GUI.Label(new Rect(20, 48, 400, 30), $"Köy: {gm.CompletedUpgrades}/{gm.TotalUpgrades} onarıldı", style);
        }

        // Nişangâh
        GUI.Label(new Rect(w / 2 - 5, h / 2 - 14, 20, 30), "·", style);

        if (player != null && player.CurrentTarget != null)
            GUI.Label(new Rect(0, h * 0.62f, w, 30), player.CurrentTarget.Prompt, bigStyle);

        if (Time.time < messageUntil && !string.IsNullOrEmpty(message))
            GUI.Label(new Rect(w * 0.15f, h * 0.75f, w * 0.7f, 80), message, bigStyle);

        if (Cursor.lockState != CursorLockMode.Locked)
            GUI.Label(new Rect(0, h * 0.4f, w, 30), "Devam etmek için tıkla", bigStyle);
    }
}
