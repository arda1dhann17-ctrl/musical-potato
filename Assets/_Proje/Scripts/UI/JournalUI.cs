using UnityEngine;

/// <summary>Dedenin defteri (J): bulunan mektup sayfalarını okursun, bulunmayanların hangi evde olduğunu görürsün.</summary>
public class JournalUI : MonoBehaviour
{
    public static int SelectedPage;
    Vector2 scroll;
    GUIStyle pageStyle;

    void OnGUI()
    {
        if (GameFlow.State != FlowState.Journal) return;
        UI.Init();
        var gm = GameManager.Instance;
        float s = UI.S, w = Screen.width, h = Screen.height;

        UI.Fill(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, 0.75f));
        var area = UI.Centered(Mathf.Min(1400 * s, w - 40), Mathf.Min(900 * s, h - 40));
        UI.Panel(area);
        float x = area.x + 40 * s, y = area.y + 26 * s;

        GUI.Label(new Rect(x, y, area.width - 80 * s, 60 * s), Loc.T("DEDENİN DEFTERİ", "GRANDFATHER'S JOURNAL"), UI.Header);
        GUI.Label(new Rect(x, y + 8 * s, area.width - 80 * s, 50 * s),
            Loc.T($"Mektup sayfaları: <b>{gm.LetterCount}/{Letters.Count}</b>", $"Letter pages: <b>{gm.LetterCount}/{Letters.Count}</b>"), UI.LabelRight);
        y += 90 * s;

        // Sol: sayfa listesi
        float listW = 380 * s, rowH = 74 * s;
        for (int i = 0; i < Letters.Count; i++)
        {
            bool found = gm.HasLetter(i);
            string label = found ? Loc.T($"{i + 1}. sayfa", $"Page {i + 1}") : $"{i + 1}. ???";
            var r = new Rect(x, y + i * rowH, listW, rowH - 10 * s);
            if (i == SelectedPage) UI.Fill(r, new Color(0.35f, 0.05f, 0.05f, 0.6f));
            if (UI.Btn(r, label, UI.ButtonSmall)) { SelectedPage = i; scroll = Vector2.zero; AudioManager.Play2D("tik", 0.3f, 0.8f); }
        }

        // Sağ: seçili sayfa
        var page = new Rect(x + listW + 40 * s, y, area.xMax - 40 * s - (x + listW + 40 * s), area.yMax - y - 110 * s);
        UI.Fill(page, new Color(0.85f, 0.78f, 0.62f, 0.12f));
        if (pageStyle == null || pageStyle.fontSize != (int)(26 * s))
            pageStyle = new GUIStyle(UI.Label) { fontSize = (int)(26 * s), wordWrap = true, alignment = TextAnchor.UpperLeft };
        string text = gm.HasLetter(SelectedPage)
            ? Letters.Text(SelectedPage)
            : Loc.T($"Bu sayfa henüz bulunmadı.\n\nDedenin notu: \"{Letters.Where(SelectedPage)}\"", $"This page has not been found yet.\n\nGrandfather's note: \"{Letters.Where(SelectedPage)}\"");
        var inner = new Rect(page.x + 24 * s, page.y + 20 * s, page.width - 48 * s, page.height - 40 * s);
        float textH = pageStyle.CalcHeight(new GUIContent(text), inner.width - 24 * s) + 20 * s;
        scroll = GUI.BeginScrollView(inner, scroll, new Rect(0, 0, inner.width - 24 * s, Mathf.Max(textH, inner.height)));
        GUI.Label(new Rect(0, 0, inner.width - 24 * s, textH), text, pageStyle);
        GUI.EndScrollView();

        if (UI.Btn(new Rect(area.xMax - 40 * s - 280 * s, area.yMax - 86 * s, 280 * s, 58 * s), Loc.T("KAPAT (J / Esc)", "CLOSE (J / Esc)"), UI.ButtonSmall))
            GameFlow.Instance.CloseJournal();
    }
}
