using UnityEngine;

/// <summary>Duraklatma menüsü, ölüm ekranı ve zafer ekranı.</summary>
public class OverlayUI : MonoBehaviour
{
    static bool inSettings;
    public static bool InSubmenu => inSettings;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => inSettings = false;

    void OnGUI()
    {
        var state = GameFlow.State;
        if (state != FlowState.Paused && state != FlowState.GameOver && state != FlowState.Victory) { inSettings = false; return; }
        UI.Init();
        float s = UI.S, w = Screen.width, h = Screen.height;

        UI.Fill(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, state == FlowState.GameOver ? 0.85f : 0.7f));
        UI.DrawVignette(1f, state == FlowState.GameOver ? new Color(0.35f, 0f, 0f) : Color.black);
        UI.DrawGrain(0.06f);

        if (state == FlowState.Paused) DrawPause(s, w, h);
        else if (state == FlowState.GameOver) DrawGameOver(s, w, h);
        else DrawVictory(s, w, h);
    }

    void DrawPause(float s, float w, float h)
    {
        if (inSettings)
        {
            if (UI.SettingsPanel(UI.Centered(760 * s, 520 * s))) inSettings = false;
            return;
        }
        float bw = 460 * s, bh = 70 * s, gap = 12 * s;
        float x = (w - bw) / 2f, y = h * 0.28f;
        var head = new GUIStyle(UI.Header) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, y - 110 * s, w, 70 * s), "DURAKLATILDI", head);
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };

        if (UI.Btn(new Rect(x, y, bw, bh), "DEVAM ET", center)) GameFlow.Instance.Resume();
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), "KAYDET", center)) GameFlow.Instance.SaveNow();
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), "AYARLAR", center)) inSettings = true;
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), "ANA MENÜ", center)) GameFlow.Instance.ReturnToMenu();

        GUI.Label(new Rect(0, y + bh + 30 * s, w, 40 * s), $"Kayıt: {GameFlow.Instance.CurrentSave}   ·   Ana menüye dönünce oyun kendiliğinden kaydedilir.",
            new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.MiddleCenter });
    }

    void DrawGameOver(float s, float w, float h)
    {
        var title = new GUIStyle(UI.Title) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(96 * s) };
        UI.Shadowed(new Rect(0, h * 0.22f, w, 140 * s), "KARANLIK SENİ ALDI", title, 4f);
        GUI.Label(new Rect(0, h * 0.22f + 140 * s, w, 50 * s), "Köy bu gece de sessizliğe gömüldü. Her şey en baştan başlayacak.", new GUIStyle(UI.Subtitle) { alignment = TextAnchor.MiddleCenter });

        float bw = 520 * s, bh = 70 * s, x = (w - bw) / 2f, y = h * 0.55f;
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };
        if (UI.Btn(new Rect(x, y, bw, bh), "BAŞTAN BAŞLA", center)) GameFlow.Instance.RestartFromBeginning();
        if (UI.Btn(new Rect(x, y + bh + 12 * s, bw, bh), "ANA MENÜ", center)) GameFlow.Instance.ReturnToMenu();
    }

    void DrawVictory(float s, float w, float h)
    {
        var title = new GUIStyle(UI.Title) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(90 * s) };
        title.normal.textColor = new Color(0.95f, 0.75f, 0.4f);
        UI.Shadowed(new Rect(0, h * 0.2f, w, 140 * s), "ŞAFAK SÖKTÜ", title, 4f);
        int mins = Mathf.FloorToInt(GameFlow.Instance.PlayTime / 60f);
        GUI.Label(new Rect(w * 0.2f, h * 0.2f + 150 * s, w * 0.6f, 160 * s),
            $"Karaçam'ın bütün ışıkları yandı. Çanın sesi vadide yankılandı ve karanlıktaki şeyler ormana çekildi.\n\nSüre: {mins} dakika\n\n<i>Bu bir prototip: hikâyenin devamı ve yorumların için teşekkürler!</i>",
            UI.LabelCenter);
        float bw = 460 * s, bh = 70 * s;
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };
        if (UI.Btn(new Rect((w - bw) / 2f, h * 0.68f, bw, bh), "ANA MENÜ", center)) GameFlow.Instance.ReturnToMenu();
    }
}
