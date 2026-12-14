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
        GUI.Label(new Rect(0, y - 110 * s, w, 70 * s), Loc.T("DURAKLATILDI", "PAUSED"), head);
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };

        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("DEVAM ET", "RESUME"), center)) GameFlow.Instance.Resume();
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("KAYDET", "SAVE"), center)) GameFlow.Instance.SaveNow();
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("DEFTER (J)", "JOURNAL (J)"), center)) GameFlow.Instance.OpenJournal();
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("AYARLAR", "SETTINGS"), center)) inSettings = true;
        y += bh + gap;
        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("ANA MENÜ", "MAIN MENU"), center)) GameFlow.Instance.ReturnToMenu();

        GUI.Label(new Rect(0, y + bh + 30 * s, w, 40 * s), Loc.T($"Kayıt: {GameFlow.Instance.CurrentSave}   ·   Ana menüye dönünce oyun kendiliğinden kaydedilir.", $"Save: {GameFlow.Instance.CurrentSave}   ·   The game saves automatically when you return to the main menu."),
            new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.MiddleCenter });
    }

    void DrawGameOver(float s, float w, float h)
    {
        var title = new GUIStyle(UI.Title) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(96 * s) };
        UI.Shadowed(new Rect(0, h * 0.22f, w, 140 * s), Loc.T("KARANLIK SENİ ALDI", "THE DARKNESS TOOK YOU"), title, 4f);
        GUI.Label(new Rect(0, h * 0.22f + 140 * s, w, 50 * s), Loc.T("Köy bu gece de sessizliğe gömüldü. Her şey en baştan başlayacak.", "The village sank into silence once more. Everything starts over."), new GUIStyle(UI.Subtitle) { alignment = TextAnchor.MiddleCenter });

        float bw = 520 * s, bh = 70 * s, x = (w - bw) / 2f, y = h * 0.55f;
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };
        if (UI.Btn(new Rect(x, y, bw, bh), Loc.T("BAŞTAN BAŞLA", "START OVER"), center)) GameFlow.Instance.RestartFromBeginning();
        if (UI.Btn(new Rect(x, y + bh + 12 * s, bw, bh), Loc.T("ANA MENÜ", "MAIN MENU"), center)) GameFlow.Instance.ReturnToMenu();
    }

    void DrawVictory(float s, float w, float h)
    {
        var title = new GUIStyle(UI.Title) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(90 * s) };
        title.normal.textColor = new Color(0.95f, 0.75f, 0.4f);
        UI.Shadowed(new Rect(0, h * 0.2f, w, 140 * s), Loc.T("ŞAFAK SÖKTÜ", "DAWN BREAKS"), title, 4f);
        int mins = Mathf.FloorToInt(GameFlow.Instance.PlayTime / 60f);
        var gm = GameManager.Instance;
        int rescued = 0;
        foreach (var hse in HouseEvent.All) if (hse is RescueHouse && hse.Solved) rescued++;
        GUI.Label(new Rect(w * 0.15f, h * 0.2f + 150 * s, w * 0.7f, 220 * s),
            Loc.T($"Ahit defteri kül oldu. Kara çamların arasındaki şeyler güneşle birlikte çekildi ve Karaçam'ın borcu silindi.\nKurtardığın köylüler: {rescued}/2   Temizlenen evler: {gm.SolvedHouses}/{gm.TotalHouses}\nElif'i ve \"Bilinmeyen\"in kayıp yıllarını kimse geri getiremedi.\n\nSüre: {mins} dakika\n\n<i>Bu bir prototip: oynadığın ve yorumların için teşekkürler!</i>",
                  $"The pact ledger is ash. The things among the black pines withdrew with the sun, and Karaçam's debt is cleared.\nVillagers rescued: {rescued}/2   Houses cleansed: {gm.SolvedHouses}/{gm.TotalHouses}\nNo one could bring back Elif, or the lost years of \"the Unknown\".\n\nTime: {mins} minutes\n\n<i>This is a prototype: thank you for playing and for your feedback!</i>"),
            UI.LabelCenter);
        float bw = 460 * s, bh = 70 * s;
        var center = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter };
        if (UI.Btn(new Rect((w - bw) / 2f, h * 0.74f, bw, bh), Loc.T("ANA MENÜ", "MAIN MENU"), center)) GameFlow.Instance.ReturnToMenu();
    }
}
