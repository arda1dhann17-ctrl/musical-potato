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

    public static Vector2 Move()
    {
        if (K == null) return Vector2.zero;
        float x = (K.dKey.isPressed ? 1 : 0) - (K.aKey.isPressed ? 1 : 0);
        float y = (K.wKey.isPressed ? 1 : 0) - (K.sKey.isPressed ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, piksel cinsinden.</summary>
    public static Vector2 Look() => M != null ? M.delta.ReadValue() : Vector2.zero;
    public static float Scroll() => M != null ? Mathf.Sign(M.scroll.ReadValue().y) * (Mathf.Abs(M.scroll.ReadValue().y) > 0.01f ? 1 : 0) : 0f;
    public static bool Run() => K != null && K.leftShiftKey.isPressed;
    public static bool Crouch() => K != null && (K.cKey.isPressed || K.leftCtrlKey.isPressed);
    public static bool InteractPressed() => K != null && K.eKey.wasPressedThisFrame;
    public static bool FlashlightPressed() => K != null && K.fKey.wasPressedThisFrame;
    public static bool UsePressed() => K != null && K.qKey.wasPressedThisFrame;
    public static bool PausePressed() => K != null && (K.escapeKey.wasPressedThisFrame || K.pKey.wasPressedThisFrame);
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
    public static Vector2 Move()
    {
        float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, yaklaşık piksel cinsinden.</summary>
    public static Vector2 Look() => new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
    public static float Scroll() { float s = Input.mouseScrollDelta.y; return Mathf.Abs(s) > 0.01f ? Mathf.Sign(s) : 0f; }
    public static bool Run() => Input.GetKey(KeyCode.LeftShift);
    public static bool Crouch() => Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl);
    public static bool InteractPressed() => Input.GetKeyDown(KeyCode.E);
    public static bool FlashlightPressed() => Input.GetKeyDown(KeyCode.F);
    public static bool UsePressed() => Input.GetKeyDown(KeyCode.Q);
    public static bool PausePressed() => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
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
}
