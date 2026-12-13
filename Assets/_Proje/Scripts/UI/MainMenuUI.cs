using System.Collections.Generic;
using UnityEngine;

/// <summary>Ana menü: BAŞLA, KAYITLAR, AYARLAR.</summary>
public class MainMenuUI : MonoBehaviour
{
    enum Page { Main, NewGame, Saves, Settings, ConfirmDelete, Platform }

    Page page = Page.Main;
    string newName = "";
    bool focusName;
    List<SaveData> saves = new List<SaveData>();
    string deleteTarget;
    Vector2 scroll;
    float flicker = 1f, flickerTimer;

    void Update()
    {
        // Başlık ara sıra titrer
        flickerTimer -= Time.unscaledDeltaTime;
        if (flickerTimer <= 0f)
        {
            flickerTimer = Random.Range(0.05f, Random.value < 0.15f ? 0.1f : 2.5f);
            flicker = Random.value < 0.2f ? Random.Range(0.15f, 0.6f) : 1f;
        }
    }

    void OnGUI()
    {
        if (GameFlow.State != FlowState.MainMenu) return;
        UI.Init();
        float s = UI.S;
        float w = Screen.width, h = Screen.height;

        // Arka planı karart (sol taraf daha koyu, yazılar okunsun)
        UI.DrawVignette(0.95f, Color.black);
        for (int i = 0; i < 20; i++)
            UI.Fill(new Rect(0, 0, w * (0.75f - i * 0.03f), h), new Color(0f, 0f, 0f, 0.05f));
        UI.DrawGrain(0.06f);

        float left = 110 * s;
        var titleStyle = UI.Title;
        var c = titleStyle.normal.textColor;
        titleStyle.normal.textColor = new Color(c.r, c.g, c.b, flicker);
        UI.Shadowed(new Rect(left, 90 * s, w, 160 * s), GameFlow.Instance.gameTitle, titleStyle, 5f);
        titleStyle.normal.textColor = c;
        GUI.Label(new Rect(left + 8 * s, 235 * s, w, 40 * s), GameFlow.Instance.gameSubtitle, UI.Subtitle);

        if (GameSettings.PhoneSupport && !GameSettings.PlatformChosen) page = Page.Platform;

        switch (page)
        {
            case Page.Platform: DrawPlatform(left, s, w); break;
            case Page.Main: DrawMain(left, s); break;
            case Page.NewGame: DrawNewGame(left, s); break;
            case Page.Saves: DrawSaves(left, s); break;
            case Page.ConfirmDelete: DrawConfirmDelete(left, s); break;
            case Page.Settings:
                if (UI.SettingsPanel(new Rect(left, 330 * s, 760 * s, 520 * s))) page = Page.Main;
                break;
        }

        GUI.Label(new Rect(w - 520 * s, h - 60 * s, 500 * s, 40 * s), "Kulaklıkla oynaman önerilir.", new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.MiddleRight });
    }

    void DrawMain(float left, float s)
    {
        float y = 360 * s, bw = 420 * s, bh = 72 * s, gap = 14 * s;
        if (UI.Btn(new Rect(left, y, bw, bh), "BAŞLA")) { page = Page.NewGame; newName = SuggestName(); focusName = true; }
        y += bh + gap;
        if (UI.Btn(new Rect(left, y, bw, bh), "KAYITLAR")) { saves = SaveSystem.ListAll(); page = Page.Saves; scroll = Vector2.zero; }
        y += bh + gap;
        if (UI.Btn(new Rect(left, y, bw, bh), "AYARLAR")) page = Page.Settings;
        if (GameSettings.PhoneSupport)
        {
            y += bh + gap;
            if (UI.Btn(new Rect(left, y, bw, bh * 0.75f), GameSettings.TouchMode ? "Kontrol: TELEFON" : "Kontrol: BİLGİSAYAR", UI.ButtonSmall))
                GameSettings.PlatformChosen = false;
        }
#if !UNITY_WEBGL || UNITY_EDITOR
        y += bh + gap * 3;
        if (UI.Btn(new Rect(left, y, bw, bh * 0.75f), "ÇIKIŞ", UI.ButtonSmall)) QuitGame();
#endif
    }

    /// <summary>Oyunun başında: bilgisayarda mı telefonda mı oynanacak?</summary>
    void DrawPlatform(float left, float s, float w)
    {
        float y = 330 * s;
        GUI.Label(new Rect(left, y, w - left * 2, 60 * s), "Nerede oynuyorsun?", UI.Header);
        y += 90 * s;
        float bw = Mathf.Min(520 * s, (w - left * 2 - 30 * s) / 2f), bh = 170 * s;
        var big = new GUIStyle(UI.Button) { alignment = TextAnchor.MiddleCenter, wordWrap = true, richText = true };
        bool touch = GameSettings.TouchMode;
        if (UI.Btn(new Rect(left, y, bw, bh), (touch ? "" : "» ") + "BİLGİSAYAR\n<size=" + (int)(24 * s) + ">klavye + fare</size>", big))
        {
            GameSettings.TouchMode = false;
            GameSettings.PlatformChosen = true;
            page = Page.Main;
        }
        if (UI.Btn(new Rect(left + bw + 30 * s, y, bw, bh), (touch ? "» " : "") + "TELEFON\n<size=" + (int)(24 * s) + ">dokunmatik</size>", big))
        {
            GameSettings.TouchMode = true;
            GameSettings.PlatformChosen = true;
            page = Page.Main;
        }
        GUI.Label(new Rect(left, y + bh + 30 * s, w - left * 2, 80 * s),
            "Telefonda telefonu yan çevir ve tam ekran oyna. Seçimi ana menüden sonra da değiştirebilirsin.", UI.LabelSmall);
    }

    void DrawNewGame(float left, float s)
    {
        var area = new Rect(left, 330 * s, 760 * s, 400 * s);
        UI.Panel(area);
        float x = area.x + 40 * s, y = area.y + 30 * s, w = area.width - 80 * s;
        GUI.Label(new Rect(x, y, w, 60 * s), "YENİ OYUN", UI.Header);
        y += 85 * s;
        GUI.Label(new Rect(x, y, w, 40 * s), "Kaydına bir isim ver:", UI.Label);
        y += 48 * s;

        GUI.SetNextControlName("kayitAdi");
        newName = GUI.TextField(new Rect(x, y, w, 64 * s), newName, 24, UI.TextField);
        if (focusName) { GUI.FocusControl("kayitAdi"); focusName = false; }
        y += 76 * s;

        string trimmed = newName.Trim();
        if (trimmed.Length > 0 && SaveSystem.Exists(trimmed))
            GUI.Label(new Rect(x, y, w, 40 * s), "<color=#d65a4a>Bu isimde bir kayıt var; başlarsan üstüne yazılır.</color>", UI.LabelSmall);

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        float by = area.yMax - 80 * s;
        if ((UI.Btn(new Rect(x, by, 260 * s, 56 * s), "BAŞLA", UI.ButtonSmall, trimmed.Length > 0) || enter) && trimmed.Length > 0)
        {
            if (SaveSystem.Exists(trimmed)) SaveSystem.Delete(trimmed);
            GameFlow.Instance.StartNewGame(trimmed);
            page = Page.Main;
        }
        if (UI.Btn(new Rect(x + 280 * s, by, 220 * s, 56 * s), "GERİ", UI.ButtonSmall)) page = Page.Main;
    }

    void DrawSaves(float left, float s)
    {
        var area = new Rect(left, 330 * s, 900 * s, 620 * s);
        UI.Panel(area);
        float x = area.x + 40 * s, y = area.y + 30 * s, w = area.width - 80 * s;
        GUI.Label(new Rect(x, y, w, 60 * s), "KAYITLAR", UI.Header);
        y += 85 * s;

        var listRect = new Rect(x, y, w, area.yMax - y - 100 * s);
        if (saves.Count == 0)
        {
            GUI.Label(listRect, "Henüz bir kayıt yok. BAŞLA ile yeni bir oyun aç; oyun kendiliğinden kaydedilir.", UI.Label);
        }
        else
        {
            float rowH = 96 * s;
            scroll = GUI.BeginScrollView(listRect, scroll, new Rect(0, 0, w - 24 * s, saves.Count * rowH));
            for (int i = 0; i < saves.Count; i++)
            {
                var d = saves[i];
                var row = new Rect(0, i * rowH, w - 24 * s, rowH - 10 * s);
                UI.Fill(row, new Color(1f, 1f, 1f, i % 2 == 0 ? 0.04f : 0.02f));
                GUI.Label(new Rect(row.x + 16 * s, row.y + 6 * s, row.width * 0.6f, 44 * s), $"<b>{d.name}</b>", UI.Label);
                int mins = Mathf.FloorToInt(d.playTime / 60f);
                GUI.Label(new Rect(row.x + 16 * s, row.y + 46 * s, row.width * 0.65f, 36 * s),
                    $"{d.savedAt}   ·   Köy {d.completedUpgrades}/{d.totalUpgrades}   ·   Can {d.health}   ·   {mins} dk", UI.LabelSmall);
                if (UI.Btn(new Rect(row.xMax - 330 * s, row.y + 18 * s, 170 * s, 52 * s), "YÜKLE", UI.ButtonSmall))
                {
                    GameFlow.Instance.LoadGame(d);
                    page = Page.Main;
                }
                if (UI.Btn(new Rect(row.xMax - 150 * s, row.y + 18 * s, 130 * s, 52 * s), "SİL", UI.ButtonSmall))
                {
                    deleteTarget = d.name;
                    page = Page.ConfirmDelete;
                }
            }
            GUI.EndScrollView();
        }

        if (UI.Btn(new Rect(x, area.yMax - 80 * s, 220 * s, 56 * s), "GERİ", UI.ButtonSmall)) page = Page.Main;
    }

    void DrawConfirmDelete(float left, float s)
    {
        var area = new Rect(left, 330 * s, 760 * s, 280 * s);
        UI.Panel(area);
        float x = area.x + 40 * s, y = area.y + 40 * s, w = area.width - 80 * s;
        GUI.Label(new Rect(x, y, w, 90 * s), $"\"{deleteTarget}\" kaydı silinsin mi? Bu geri alınamaz.", UI.Label);
        float by = area.yMax - 90 * s;
        if (UI.Btn(new Rect(x, by, 220 * s, 56 * s), "EVET, SİL", UI.ButtonSmall))
        {
            SaveSystem.Delete(deleteTarget);
            saves = SaveSystem.ListAll();
            page = Page.Saves;
        }
        if (UI.Btn(new Rect(x + 240 * s, by, 220 * s, 56 * s), "VAZGEÇ", UI.ButtonSmall)) page = Page.Saves;
    }

    static string SuggestName()
    {
        for (int i = 1; i < 100; i++)
        {
            string n = "Kayıt " + i;
            if (!SaveSystem.Exists(n)) return n;
        }
        return "Kayıt";
    }

    /// <summary>Oyundan çıkar. Unity editöründe Application.Quit çalışmadığı için Play modunu durdurur.</summary>
    static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
