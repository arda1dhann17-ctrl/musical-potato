using UnityEngine;

/// <summary>Birinci şahıs hareket, bakış, fener ve etkileşim.</summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Camera cam;
    public Light flashlight;

    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    [Tooltip("Derece / piksel")]
    public float mouseSensitivity = 0.12f;
    public float interactDistance = 3f;
    public float gravity = -20f;

    public IInteractable CurrentTarget { get; private set; }

    CharacterController controller;
    float pitch;
    float verticalVelocity;
    float shakeTime;
    float flickerUntil;
    float baseFlashIntensity;
    Vector3 camBasePos;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (cam == null) cam = GetComponentInChildren<Camera>();
        camBasePos = cam.transform.localPosition;
        if (flashlight) baseFlashIntensity = flashlight.intensity;
        LockCursor(true);
    }

    void Update()
    {
        if (InputBridge.EscapePressed()) LockCursor(false);
        else if (InputBridge.ClickPressed() && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);

        if (Cursor.lockState == CursorLockMode.Locked) Look();
        Move();
        UpdateFlashlight();
        UpdateInteraction();
        UpdateShake();
    }

    void Look()
    {
        Vector2 d = InputBridge.Look() * mouseSensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -85f, 85f);
        cam.transform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 input = InputBridge.Move();
        float speed = InputBridge.Run() ? runSpeed : walkSpeed;
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * speed;

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    void UpdateFlashlight()
    {
        if (flashlight == null) return;
        if (InputBridge.FlashlightPressed()) flashlight.enabled = !flashlight.enabled;

        // Hayalet yakındayken fener titrer.
        flashlight.intensity = Time.time < flickerUntil
            ? baseFlashIntensity * (Random.value < 0.25f ? 0.1f : Random.Range(0.6f, 1f))
            : baseFlashIntensity;
    }

    void UpdateInteraction()
    {
        CurrentTarget = null;
        var ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out var hit, interactDistance, ~0, QueryTriggerInteraction.Collide))
            CurrentTarget = hit.collider.GetComponentInParent<IInteractable>();

        if (CurrentTarget != null && InputBridge.InteractPressed())
            CurrentTarget.Interact(this);
    }

    void UpdateShake()
    {
        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            cam.transform.localPosition = camBasePos + Random.insideUnitSphere * 0.08f;
        }
        else
        {
            cam.transform.localPosition = camBasePos;
        }
    }

    public void Shake(float seconds) => shakeTime = Mathf.Max(shakeTime, seconds);

    public void Flicker(float seconds) => flickerUntil = Mathf.Max(flickerUntil, Time.time + seconds);

    /// <summary>Fener açıkken bu nokta ışık konisinin içinde mi?</summary>
    public bool IsLighting(Vector3 point)
    {
        if (flashlight == null || !flashlight.enabled) return false;
        Vector3 toPoint = point - flashlight.transform.position;
        if (toPoint.magnitude > flashlight.range) return false;
        return Vector3.Angle(flashlight.transform.forward, toPoint) < flashlight.spotAngle * 0.5f;
    }

    static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
