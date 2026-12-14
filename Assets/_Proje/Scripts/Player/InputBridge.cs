using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Klavye/fare okumasını tek yerde toplar. Proje eski Input Manager'ı da
/// yeni Input System'i de kullansa çalışır.
/// </summary>
public static class InputBridge
{
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    static Keyboard K => Keyboard.current;
    static Mouse M => Mouse.current;

    static Vector2 KMove()
    {
        if (K == null) return Vector2.zero;
        float x = (K.dKey.isPressed ? 1 : 0) - (K.aKey.isPressed ? 1 : 0);
        float y = (K.wKey.isPressed ? 1 : 0) - (K.sKey.isPressed ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, piksel cinsinden.</summary>
    static Vector2 KLook() => M != null ? M.delta.ReadValue() : Vector2.zero;
    static float KScroll() => M != null ? Mathf.Sign(M.scroll.ReadValue().y) * (Mathf.Abs(M.scroll.ReadValue().y) > 0.01f ? 1 : 0) : 0f;
    static bool KRun() => K != null && K.leftShiftKey.isPressed;
    static bool KCrouch() => K != null && (K.cKey.isPressed || K.leftCtrlKey.isPressed);
    static bool KInteractPressed() => K != null && K.eKey.wasPressedThisFrame;
    static bool KFlashlightPressed() => K != null && K.fKey.wasPressedThisFrame;
    static bool KUsePressed() => K != null && K.qKey.wasPressedThisFrame;
    static bool KPausePressed() => K != null && (K.escapeKey.wasPressedThisFrame || K.pKey.wasPressedThisFrame);
    static bool KJournalPressed() => K != null && K.jKey.wasPressedThisFrame;
    public static bool ContinuePressed() => (K != null && (K.spaceKey.wasPressedThisFrame || K.enterKey.wasPressedThisFrame)) || (M != null && M.leftButton.wasPressedThisFrame);
    public static bool SkipPressed() => K != null && K.escapeKey.wasPressedThisFrame;
    public static bool ClickPressed() => M != null && M.leftButton.wasPressedThisFrame;

    /// <summary>1-9 tuşlarından basılan (yoksa -1).</summary>
    public static int NumberPressed()
    {
        if (K == null) return -1;
        Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
        for (int i = 0; i < keys.Length; i++) if (K[keys[i]].wasPressedThisFrame) return i;
        return -1;
    }
#else
    static Vector2 KMove()
    {
        float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, yaklaşık piksel cinsinden.</summary>
    static Vector2 KLook() => new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
    static float KScroll() { float s = Input.mouseScrollDelta.y; return Mathf.Abs(s) > 0.01f ? Mathf.Sign(s) : 0f; }
    static bool KRun() => Input.GetKey(KeyCode.LeftShift);
    static bool KCrouch() => Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl);
    static bool KInteractPressed() => Input.GetKeyDown(KeyCode.E);
    static bool KFlashlightPressed() => Input.GetKeyDown(KeyCode.F);
    static bool KUsePressed() => Input.GetKeyDown(KeyCode.Q);
    static bool KPausePressed() => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
    static bool KJournalPressed() => Input.GetKeyDown(KeyCode.J);
    public static bool ContinuePressed() => Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0);
    public static bool SkipPressed() => Input.GetKeyDown(KeyCode.Escape);
    public static bool ClickPressed() => Input.GetMouseButtonDown(0);

    /// <summary>1-9 tuşlarından basılan (yoksa -1).</summary>
    public static int NumberPressed()
    {
        for (int i = 0; i < 9; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i;
        return -1;
    }
#endif

    // ---------- Klavye/fare + dokunmatik kontroller birlikte ----------

    public static Vector2 Move()
    {
        var k = KMove();
        return k.sqrMagnitude > 0.01f ? k : TouchControls.MoveVec;
    }
    /// <summary>Bakış hareketi (fare veya parmak kaydırma), yaklaşık piksel cinsinden.</summary>
    // Telefon modunda fare hareketi yok sayılır (tarayıcının dokunuştan ürettiği sahte fare olayları bakışı zıplatmasın).
    public static Vector2 Look() => (GameSettings.TouchMode ? Vector2.zero : KLook()) + TouchControls.LookDelta;
    public static float Scroll() => TouchControls.NextPressed ? -1f : KScroll();
    public static bool Run() => KRun() || TouchControls.RunHeld;
    public static bool Crouch() => KCrouch() || TouchControls.CrouchOn;
    public static bool InteractPressed() => KInteractPressed() || TouchControls.InteractPressed;
    public static bool FlashlightPressed() => KFlashlightPressed() || TouchControls.FlashlightPressed;
    public static bool UsePressed() => KUsePressed() || TouchControls.UsePressed;
    public static bool PausePressed() => KPausePressed() || TouchControls.PausePressed;
    public static bool JournalPressed() => KJournalPressed();
}
