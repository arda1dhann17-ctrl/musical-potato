using UnityEngine;

/// <summary>
/// Arayüz için ortak stiller ve çizim yardımcıları (Unity'nin dahili IMGUI sistemi,
/// ek paket gerektirmez). Renkleri ve yazı boyutlarını buradan değiştirebilirsin.
/// </summary>
public static class UI
{
    public static readonly Color Bone = new Color(0.86f, 0.82f, 0.74f);
    public static readonly Color Blood = new Color(0.62f, 0.05f, 0.05f);
    public static readonly Color BloodBright = new Color(0.9f, 0.15f, 0.12f);
    public static readonly Color Dim = new Color(0.55f, 0.52f, 0.48f);
    public static readonly Color PanelBg = new Color(0.02f, 0.02f, 0.025f, 0.88f);

    public static GUIStyle Title, Subtitle, Header, Button, ButtonSmall, Dropdown, DropdownItem, Label, LabelCenter, LabelSmall, LabelRight, TextField, Box;
    public static Texture2D White => Texture2D.whiteTexture;
    public static Texture2D Vignette { get; private set; }
    public static Texture2D Grain { get; private set; }
    public static Texture2D Heart { get; private set; }

    static int builtForHeight = -1;

    /// <summary>Ekran yüksekliğine göre ölçek (1080p = 1).</summary>
    public static float S => Mathf.Max(0.55f, Screen.height / 1080f);

    public static void Init()
    {
        if (builtForHeight == Screen.height && Title != null) return;
        builtForHeight = Screen.height;
        float s = S;

        Title = new GUIStyle(GUI.skin.label) { fontSize = (int)(120 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        Title.normal.textColor = Blood;
        Subtitle = new GUIStyle(GUI.skin.label) { fontSize = (int)(26 * s), fontStyle = FontStyle.Italic, alignment = TextAnchor.MiddleLeft };
        Subtitle.normal.textColor = Dim;
        Header = new GUIStyle(GUI.skin.label) { fontSize = (int)(48 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        Header.normal.textColor = Bone;

        Button = MakeButton((int)(40 * s), TextAnchor.MiddleLeft);
        ButtonSmall = MakeButton((int)(26 * s), TextAnchor.MiddleCenter);
        Dropdown = MakeButton((int)(26 * s), TextAnchor.MiddleLeft);
        Dropdown.normal.background = Tex(new Color(0.08f, 0.07f, 0.07f, 0.95f));
        Dropdown.focused.background = Dropdown.normal.background;
        DropdownItem = MakeButton((int)(26 * s), TextAnchor.MiddleLeft);

        Label = new GUIStyle(GUI.skin.label) { fontSize = (int)(26 * s), wordWrap = true, richText = true };
        Label.normal.textColor = Bone;
        LabelCenter = new GUIStyle(Label) { alignment = TextAnchor.MiddleCenter };
        LabelSmall = new GUIStyle(Label) { fontSize = (int)(20 * s) };
        LabelSmall.normal.textColor = Dim;
        LabelRight = new GUIStyle(Label) { alignment = TextAnchor.UpperRight };

        TextField = new GUIStyle(GUI.skin.textField) { fontSize = (int)(34 * s), alignment = TextAnchor.MiddleLeft, padding = new RectOffset(14, 14, 6, 6) };
        TextField.normal.background = Tex(new Color(0.08f, 0.07f, 0.07f, 0.95f));
        TextField.focused.background = Tex(new Color(0.12f, 0.08f, 0.08f, 0.95f));
        TextField.normal.textColor = TextField.focused.textColor = Bone;

        Box = new GUIStyle(GUI.skin.box);
        Box.normal.background = Tex(PanelBg);

        if (Vignette == null) Vignette = MakeVignette(256);
        if (Grain == null) Grain = MakeGrain(256);
        if (Heart == null) Heart = MakeHeart(64);
    }

    static GUIStyle MakeButton(int size, TextAnchor align)
    {
        var b = new GUIStyle(GUI.skin.button) { fontSize = size, alignment = align, fontStyle = FontStyle.Bold, padding = new RectOffset(18, 18, 6, 6) };
        b.normal.background = Tex(new Color(0f, 0f, 0f, 0f));
        b.hover.background = Tex(new Color(0.35f, 0.02f, 0.02f, 0.55f));
        b.active.background = Tex(new Color(0.55f, 0.03f, 0.03f, 0.75f));
        b.focused.background = b.normal.background;
        b.normal.textColor = Bone;
        b.hover.textColor = Color.white;
        b.active.textColor = Color.white;
        b.focused.textColor = Bone;
        return b;
    }

    public static Texture2D Tex(Color c)
    {
        var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    static Texture2D MakeVignette(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                t.SetPixel(x, y, new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.35f, r))));
            }
        t.Apply();
        return t;
    }

    // Beyaz kalp şekli (rengi GUI.color ile verilir). 4x4 örnekle yumuşak kenar.
    static Texture2D MakeHeart(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int inside = 0;
                for (int sy = 0; sy < 4; sy++)
                    for (int sx = 0; sx < 4; sx++)
                    {
                        float px = ((x + (sx + 0.5f) / 4f) / size * 2f - 1f) * 1.3f;
                        float py = ((y + (sy + 0.5f) / 4f) / size * 2f - 1f) * 1.3f + 0.1f;
                        float a = px * px + py * py - 1f;
                        if (a * a * a - px * px * py * py * py <= 0f) inside++;
                    }
                t.SetPixel(x, y, new Color(1f, 1f, 1f, inside / 16f));
            }
        t.Apply();
        return t;
    }

    static Texture2D MakeGrain(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float v = Random.value;
                t.SetPixel(x, y, new Color(v, v, v, Random.value * 0.5f));
            }
        t.Apply();
        return t;
    }

    // ---------- Çizim ----------

    public static void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, White);
        GUI.color = old;
    }

    public static void Panel(Rect r)
    {
        Fill(r, PanelBg);
        Fill(new Rect(r.x, r.y, r.width, 2f), new Color(Blood.r, Blood.g, Blood.b, 0.8f));
    }

    public static bool Btn(Rect r, string text, GUIStyle style = null, bool enabled = true)
    {
        bool old = GUI.enabled;
        GUI.enabled = enabled;
        bool clicked = GUI.Button(r, text, style ?? Button);
        GUI.enabled = old;
        if (clicked) AudioManager.Play2D("tik", 0.7f);
        return clicked;
    }

    static readonly System.Text.RegularExpressions.Regex ColorTag =
        new System.Text.RegularExpressions.Regex("</?color[^>]*>");

    public static void Shadowed(Rect r, string text, GUIStyle style, float offset = 3f)
    {
        var col = style.normal.textColor;
        style.normal.textColor = new Color(0f, 0f, 0f, 0.85f);
        // Gölgede renk etiketleri silinir; yoksa gölge de renkli çizilir ve yazı iki kez görünür.
        string shadowText = ColorTag.Replace(text, "");
        GUI.Label(new Rect(r.x + offset, r.y + offset, r.width, r.height), shadowText, style);
        style.normal.textColor = col;
        GUI.Label(r, text, style);
    }

    /// <summary>Kenarları karartma ve film greni.</summary>
    public static void DrawVignette(float strength, Color tint)
    {
        var old = GUI.color;
        GUI.color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(strength));
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Vignette);
        GUI.color = old;
    }

    public static void DrawGrain(float alpha)
    {
        var old = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alpha);
        var uv = new Rect(Random.value, Random.value, Screen.width / 256f, Screen.height / 256f);
        GUI.DrawTextureWithTexCoords(new Rect(0, 0, Screen.width, Screen.height), Grain, uv);
        GUI.color = old;
    }

    public static Rect Centered(float w, float h, float yOffset = 0f)
        => new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f + yOffset, w, h);

    public static void Bar(Rect r, float value01, Color fill)
    {
        Fill(r, new Color(0f, 0f, 0f, 0.6f));
        Fill(new Rect(r.x + 2, r.y + 2, (r.width - 4) * Mathf.Clamp01(value01), r.height - 4), fill);
    }

    /// <summary>Ses / hassasiyet / parlaklık ayarları. GERİ'ye basılınca true döner.</summary>
    public static bool SettingsPanel(Rect area)
    {
        float s = S;
        Panel(area);
        float x = area.x + 40 * s, y = area.y + 30 * s, w = area.width - 80 * s;
        GUI.Label(new Rect(x, y, w, 60 * s), Loc.T("AYARLAR", "SETTINGS"), Header);
        y += 90 * s;

        // Dil: açılır liste. Liste açıkken alttaki ayarlar tıklanmasın diye kapatılır,
        // liste en son (üstte) çizilir.
        GUI.Label(new Rect(x, y, w * 0.4f, 40 * s), Loc.T("Dil", "Language"), Label);
        var langRect = new Rect(x + w * 0.4f, y - 4 * s, w * 0.6f, 48 * s);
        bool wasOpen = languageOpen;
        if (Btn(langRect, LanguageNames[Mathf.Clamp(GameSettings.Language, 0, 1)] + (languageOpen ? "   \u25B2" : "   \u25BC"), Dropdown))
            languageOpen = !languageOpen;
        y += 70 * s;

        bool oldEnabled = GUI.enabled;
        if (wasOpen) GUI.enabled = false;
        GameSettings.Volume = SliderRow(ref y, x, w, Loc.T("Ses", "Volume"), GameSettings.Volume, 0f, 1f, $"%{Mathf.RoundToInt(GameSettings.Volume * 100)}");
        GameSettings.Sensitivity = SliderRow(ref y, x, w, Loc.T("Fare hassasiyeti", "Mouse sensitivity"), GameSettings.Sensitivity, 0.2f, 3f, GameSettings.Sensitivity.ToString("0.0") + "x");
        GameSettings.Brightness = SliderRow(ref y, x, w, Loc.T("Parlaklık", "Brightness"), GameSettings.Brightness, 0.5f, 2f, $"%{Mathf.RoundToInt(GameSettings.Brightness * 100)}");

        GUI.Label(new Rect(x, y, w, 60 * s), Loc.T("Parlaklığı, karanlıkta yolunu zar zor seçebileceğin kadar ayarlaman önerilir.", "Set the brightness so you can barely make out your way in the dark."), LabelSmall);

        bool back = Btn(new Rect(x, area.yMax - 80 * s, 220 * s, 56 * s), Loc.T("GERİ", "BACK"), ButtonSmall);
        GUI.enabled = oldEnabled;

        if (wasOpen && languageOpen)
        {
            // Seçenekler düğmenin altında madde madde açılır
            float iy = langRect.yMax;
            Fill(new Rect(langRect.x, iy, langRect.width, langRect.height * LanguageNames.Length + 4 * s), new Color(0.03f, 0.02f, 0.02f, 0.97f));
            Fill(new Rect(langRect.x, iy, langRect.width, 2f), new Color(Blood.r, Blood.g, Blood.b, 0.8f));
            for (int i = 0; i < LanguageNames.Length; i++)
            {
                var r = new Rect(langRect.x, iy + 2 * s + i * langRect.height, langRect.width, langRect.height);
                string mark = i == GameSettings.Language ? "» " : "   ";
                if (Btn(r, mark + LanguageNames[i], DropdownItem))
                {
                    GameSettings.Language = i;
                    languageOpen = false;
                }
            }
            // Listenin dışına tıklanınca kapansın
            var e = Event.current;
            if (e.type == EventType.MouseDown) { languageOpen = false; e.Use(); }
        }

        if (back)
        {
            languageOpen = false;
            GameSettings.Save();
            return true;
        }
        return false;
    }

    static readonly string[] LanguageNames = { "TÜRKÇE", "ENGLISH" };
    static bool languageOpen;

    static float SliderRow(ref float y, float x, float w, string label, float value, float min, float max, string valueText)
    {
        float s = S;
        GUI.Label(new Rect(x, y, w * 0.4f, 40 * s), label, Label);
        GUI.Label(new Rect(x + w - 120 * s, y, 120 * s, 40 * s), valueText, LabelRight);
        float v = GUI.HorizontalSlider(new Rect(x + w * 0.4f, y + 14 * s, w * 0.6f - 140 * s, 30 * s), value, min, max);
        y += 70 * s;
        return v;
    }
}
