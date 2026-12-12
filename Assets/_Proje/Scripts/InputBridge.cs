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
    public static Vector2 Move()
    {
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float y = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, piksel cinsinden.</summary>
    public static Vector2 Look() => Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
    public static bool Run() => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
    public static bool InteractPressed() => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
    public static bool FlashlightPressed() => Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
    public static bool EscapePressed() => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    public static bool ClickPressed() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
    public static Vector2 Move()
    {
        float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    /// <summary>Fare hareketi, yaklaşık piksel cinsinden.</summary>
    public static Vector2 Look() => new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
    public static bool Run() => Input.GetKey(KeyCode.LeftShift);
    public static bool InteractPressed() => Input.GetKeyDown(KeyCode.E);
    public static bool FlashlightPressed() => Input.GetKeyDown(KeyCode.F);
    public static bool EscapePressed() => Input.GetKeyDown(KeyCode.Escape);
    public static bool ClickPressed() => Input.GetMouseButtonDown(0);
#endif
}
