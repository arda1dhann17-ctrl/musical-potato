using UnityEngine;

/// <summary>
/// Telefon için dokunmatik kontroller (ana menüde "TELEFON" seçilince açılır).
/// Sol alt: parmağını koyup sürükle, yürü. Ekranın sağında kaydır: etrafa bak.
/// Sağ alttaki düğmeler: ETKİLEŞ, FENER, KOŞ (basılı tut), ÇÖMEL, EŞYA, KULLAN. Üstte II: duraklat.
/// Kendi kendine oluşur; sahneye eklemen gerekmez.
/// </summary>
[DefaultExecutionOrder(-200)]
public class TouchControls : MonoBehaviour
{
    public static TouchControls Instance { get; private set; }

    public static Vector2 MoveVec { get; private set; }
    public static Vector2 LookDelta { get; private set; }
    public static bool RunHeld { get; private set; }
    public static bool CrouchOn { get; private set; }

    static int interactFrame = -1, flashFrame = -1, useFrame = -1, pauseFrame = -1, nextFrame = -1;
    public static bool InteractPressed => interactFrame == Time.frameCount;
    public static bool FlashlightPressed => flashFrame == Time.frameCount;
    public static bool UsePressed => useFrame == Time.frameCount;
    public static bool PausePressed => pauseFrame == Time.frameCount;
    public static bool NextPressed => nextFrame == Time.frameCount;

    enum Button { None, Interact, Flash, Run, Crouch, Use, Next, Pause }
    static readonly Button[] Buttons = { Button.Interact, Button.Flash, Button.Run, Button.Crouch, Button.Use, Button.Next, Button.Pause };

    int moveId = -1, lookId = -1, runId = -1;
    Vector2 moveOrigin, movePos;
    Texture2D circle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Instance = null;
        MoveVec = LookDelta = Vector2.zero;
        RunHeld = CrouchOn = false;
        interactFrame = flashFrame = useFrame = pauseFrame = nextFrame = -1;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        var go = new GameObject("Dokunmatik Kontroller");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<TouchControls>();
    }

    static bool On => GameSettings.TouchMode && GameFlow.Instance != null && GameFlow.State == FlowState.Playing;

    void Update()
    {
        bool on = On;
        // Oyun sırasında dokunuşları kendimiz okuruz; menülerde dokunuş = fare tıklaması olsun.
        Input.simulateMouseWithTouches = !on;
        LookDelta = Vector2.zero;
        if (!on)
        {
            MoveVec = Vector2.zero;
            moveId = lookId = runId = -1;
            RunHeld = false;
            return;
        }

        float s = UI.S;
        float lookScale = 1500f / Mathf.Max(1, Screen.width);
        Vector2 look = Vector2.zero;

        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            var gp = new Vector2(t.position.x, Screen.height - t.position.y); // ekran üstü = 0
            switch (t.phase)
            {
                case TouchPhase.Began:
                    var b = HitButton(gp, s);
                    if (b != Button.None) Press(b, t.fingerId);
                    else if (gp.x < Screen.width * 0.42f && moveId < 0) { moveId = t.fingerId; moveOrigin = movePos = gp; }
                    else if (lookId < 0) lookId = t.fingerId;
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (t.fingerId == moveId) movePos = gp;
                    else if (t.fingerId == lookId) look += t.deltaPosition * lookScale;
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (t.fingerId == moveId) moveId = -1;
                    if (t.fingerId == lookId) lookId = -1;
                    if (t.fingerId == runId) runId = -1;
                    break;
            }
        }

        LookDelta = look;
        RunHeld = runId >= 0;
        if (moveId >= 0)
        {
            Vector2 v = (movePos - moveOrigin) / (110f * s);
            v.y = -v.y; // yukarı sürükle = ileri
            v = Vector2.ClampMagnitude(v, 1f);
            MoveVec = v.magnitude < 0.12f ? Vector2.zero : v;
        }
        else MoveVec = Vector2.zero;
    }

    void Press(Button b, int finger)
    {
        int f = Time.frameCount;
        switch (b)
        {
            case Button.Interact: interactFrame = f; break;
            case Button.Flash: flashFrame = f; break;
            case Button.Use: useFrame = f; break;
            case Button.Next: nextFrame = f; break;
            case Button.Pause: pauseFrame = f; break;
            case Button.Crouch: CrouchOn = !CrouchOn; break;
            case Button.Run: runId = finger; CrouchOn = false; break;
        }
    }

    // ---------- Düğme yerleşimi ----------

    static void Layout(Button b, float s, out Vector2 c, out float r, out string label)
    {
        float w = Screen.width, h = Screen.height;
        switch (b)
        {
            case Button.Interact: c = new Vector2(w - 190 * s, h - 200 * s); r = 95 * s; label = Loc.T("ETKİLEŞ", "ACT"); break;
            case Button.Flash: c = new Vector2(w - 400 * s, h - 125 * s); r = 70 * s; label = Loc.T("FENER", "LIGHT"); break;
            case Button.Run: c = new Vector2(w - 150 * s, h - 420 * s); r = 72 * s; label = Loc.T("KOŞ", "RUN"); break;
            case Button.Crouch: c = new Vector2(w - 365 * s, h - 335 * s); r = 62 * s; label = Loc.T("ÇÖMEL", "CROUCH"); break;
            case Button.Use: c = new Vector2(w - 590 * s, h - 105 * s); r = 60 * s; label = Loc.T("KULLAN", "USE"); break;
            case Button.Next: c = new Vector2(w - 570 * s, h - 255 * s); r = 52 * s; label = Loc.T("EŞYA", "ITEM"); break;
            default: c = new Vector2(w / 2f + 330 * s, 46 * s); r = 40 * s; label = "II"; break;
        }
    }

    static Button HitButton(Vector2 gp, float s)
    {
        foreach (var b in Buttons)
        {
            Layout(b, s, out var c, out var r, out _);
            if ((gp - c).sqrMagnitude < r * r * 1.3f) return b;
        }
        return Button.None;
    }

    // ---------- Çizim ----------

    void OnGUI()
    {
        if (!GameSettings.TouchMode) return;
        GUI.depth = -50;
        UI.Init();
        float s = UI.S;
        float w = Screen.width, h = Screen.height;

        if (h > w && GameFlow.State != FlowState.MainMenu)
        {
            UI.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, 0.92f));
            GUI.Label(new Rect(0, h * 0.4f, w, 200 * s), Loc.T("Telefonu yan çevir", "Turn your phone sideways"), new GUIStyle(UI.LabelCenter) { fontSize = (int)(48 * s) });
            return;
        }
        if (!On) return;
        if (circle == null) circle = MakeCircle(128);

        var player = GameFlow.Instance.player;
        var labelStyle = new GUIStyle(UI.LabelCenter) { fontSize = (int)(22 * s), fontStyle = FontStyle.Bold };

        foreach (var b in Buttons)
        {
            Layout(b, s, out var c, out var r, out var label);
            bool active = (b == Button.Run && RunHeld) || (b == Button.Crouch && CrouchOn) ||
                          (b == Button.Flash && player != null && player.FlashlightOn) ||
                          (b == Button.Interact && player != null && player.CurrentTarget != null);
            Circle(c, r, active ? new Color(0.75f, 0.2f, 0.15f, 0.55f) : new Color(0.05f, 0.05f, 0.06f, 0.45f));
            Circle(c, r * 0.92f, new Color(1f, 1f, 1f, active ? 0.12f : 0.05f));
            labelStyle.fontSize = (int)((b == Button.Interact ? 24 : b == Button.Pause ? 28 : 20) * s);
            GUI.Label(new Rect(c.x - r, c.y - r, r * 2f, r * 2f), label, labelStyle);
        }

        // Joystick
        float baseR = 110 * s;
        if (moveId >= 0)
        {
            Circle(moveOrigin, baseR, new Color(0f, 0f, 0f, 0.35f));
            Vector2 knob = moveOrigin + Vector2.ClampMagnitude(movePos - moveOrigin, baseR);
            Circle(knob, 48 * s, new Color(0.86f, 0.82f, 0.74f, 0.45f));
        }
        else
        {
            var hint = new Vector2(230 * s, h - 230 * s);
            Circle(hint, baseR, new Color(0f, 0f, 0f, 0.25f));
            Circle(hint, 48 * s, new Color(0.86f, 0.82f, 0.74f, 0.18f));
        }
    }

    void Circle(Vector2 c, float r, Color col)
    {
        var old = GUI.color;
        GUI.color = col;
        GUI.DrawTexture(new Rect(c.x - r, c.y - r, r * 2f, r * 2f), circle);
        GUI.color = old;
    }

    static Texture2D MakeCircle(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float rad = size / 2f - 1f;
        var px = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f, size / 2f));
                px[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(rad - d));
            }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }
}
