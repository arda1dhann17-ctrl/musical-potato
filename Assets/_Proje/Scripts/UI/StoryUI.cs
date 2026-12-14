using System;
using UnityEngine;

/// <summary>
/// Yeni oyunun başında bir kez gösterilen hikâye. Metin
/// Assets/_Proje/Resources/Hikaye/hikaye.txt dosyasından okunur; sayfalar
/// tek başına "---" yazan satırlarla ayrılır. Hikâyeyi değiştirmek için o dosyayı düzenle.
/// </summary>
public class StoryUI : MonoBehaviour
{
    public static StoryUI Instance { get; private set; }

    [Tooltip("Saniyede yazılan harf sayısı.")]
    public float charsPerSecond = 38f;

    string[] pages;
    int page;
    float shown, fade;
    Action onDone;
    bool active;
    GUIStyle textStyle, hintStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake() => Instance = this;

    public void Begin(Action done)
    {
        onDone = done;
        var asset = Loc.En ? Resources.Load<TextAsset>("Hikaye/hikaye_en") : null;
        if (asset == null) asset = Resources.Load<TextAsset>("Hikaye/hikaye");
        string text = asset != null ? asset.text : Loc.T("Hikâye dosyası bulunamadı.", "Story file not found.");
        pages = text.Replace("\r", "").Split(new[] { "\n---\n" }, StringSplitOptions.RemoveEmptyEntries);
        page = 0;
        shown = 0f;
        fade = 0f;
        active = true;
        AudioManager.Play2D("fisilti", 0.35f, 0.8f);
    }

    void Update()
    {
        if (!active || GameFlow.State != FlowState.Story) return;
        fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime * 1.5f);
        shown += Time.unscaledDeltaTime * charsPerSecond;

        if (InputBridge.SkipPressed()) { Finish(); return; }
        if (InputBridge.ContinuePressed())
        {
            if (shown < pages[page].Trim().Length) shown = 99999f;
            else Next();
        }
    }

    void Next()
    {
        page++;
        shown = 0f;
        AudioManager.Play2D("tik", 0.3f, 0.6f);
        if (page >= pages.Length) Finish();
    }

    void Finish()
    {
        active = false;
        onDone?.Invoke();
    }

    void OnGUI()
    {
        if (!active || GameFlow.State != FlowState.Story) return;
        UI.Init();
        float s = UI.S, w = Screen.width, h = Screen.height;
        if (textStyle == null || textStyle.fontSize != (int)(34 * s))
        {
            textStyle = new GUIStyle(UI.Label) { fontSize = (int)(34 * s), alignment = TextAnchor.MiddleCenter, wordWrap = true };
            hintStyle = new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.MiddleCenter };
        }

        UI.Fill(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, 0.92f * fade));
        UI.DrawGrain(0.05f);

        string full = pages[page].Trim();
        int n = Mathf.Clamp(Mathf.FloorToInt(shown), 0, full.Length);
        var col = textStyle.normal.textColor;
        textStyle.normal.textColor = new Color(UI.Bone.r, UI.Bone.g, UI.Bone.b, fade);
        GUI.Label(new Rect(w * 0.18f, h * 0.2f, w * 0.64f, h * 0.55f), full.Substring(0, n), textStyle);
        textStyle.normal.textColor = col;

        GUI.Label(new Rect(0, h - 90 * s, w, 40 * s), $"{page + 1} / {pages.Length}        " + Loc.T("Devam: Boşluk / Tık        Geç: Esc", "Continue: Space / Click        Skip: Esc"), hintStyle);
    }
}
