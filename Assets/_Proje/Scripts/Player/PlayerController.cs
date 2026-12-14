using UnityEngine;

/// <summary>
/// Birinci şahıs oyuncu: yürüme, koşma (dayanıklılık), çömelme, fener (pil),
/// etkileşim, eşya kullanma ve korku efektleri.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Camera cam;
    public Light flashlight;

    [Header("Hareket")]
    public float walkSpeed = 3.2f;
    public float runSpeed = 5.8f;
    public float crouchSpeed = 1.6f;
    public float gravity = -20f;
    [Tooltip("Kaç saniye koşabilirsin.")]
    public float staminaSeconds = 6f;
    public float staminaRegen = 0.6f;

    [Header("Bakış")]
    [Tooltip("Derece / piksel (Ayarlar'daki hassasiyetle çarpılır).")]
    public float mouseSensitivity = 0.12f;
    public float standEyeHeight = 1.62f;
    public float crouchEyeHeight = 1.0f;

    [Header("Fener")]
    [Tooltip("Basit fener: menzil (metre), açı (derece), parlaklık.")]
    public float basicRange = 24f, basicAngle = 52f, basicIntensity = 4.2f;
    [Tooltip("Dükkândan alınan güçlü el feneri.")]
    public float bigRange = 36f, bigAngle = 62f, bigIntensity = 5.5f;
    [Tooltip("Fenerin hemen önünü aydınlatan geniş, yumuşak ışık (ayak ucunu görebilmek için).")]
    public float spillRange = 8f, spillAngle = 110f, spillIntensity = 1.1f;
    [Tooltip("Pil bitince fener sönmez: bu menzil ve parlaklıkla zayıf, titrek yanar. Canavarı kaçıramaz.")]
    public float weakRange = 7f, weakIntensity = 1.4f;
    public Color weakColor = new Color(1f, 0.62f, 0.3f);

    [Header("Etkileşim")]
    public float interactDistance = 2.8f;

    public IInteractable CurrentTarget { get; private set; }
    public int SelectedSlot { get; set; }
    public float Stamina01 { get; private set; } = 1f;
    public float Fear { get; private set; }
    public bool Crouching { get; private set; }
    /// <summary>Uzun çimenliğin içinde mi?</summary>
    public bool InTallGrass => TallGrass.At(transform.position) != null;
    /// <summary>Çimenlikte çömelmiş ve feneri kapalı: canavarlar göremez.</summary>
    public bool HiddenInGrass => Crouching && !FlashlightOn && InTallGrass;
    /// <summary>Canavarların seni duyabileceği mesafe.</summary>
    public float NoiseRadius { get; private set; }
    /// <summary>Jumpscare sırasında kontrol kapanır.</summary>
    public bool Frozen { get; set; }
    public bool FlashlightOn => flashlight != null && flashlight.enabled;
    /// <summary>Pil bitmiş, fener zayıf yanıyor.</summary>
    public bool WeakLight => GameManager.Instance != null && GameManager.Instance.Battery <= 0f;
    /// <summary>Fenerin ışığı şu an canavarı korkutacak kadar güçlü mü? (Pil bitmişse ya da titreyip söndüğü anda hayır.)</summary>
    public bool LightScares => FlashlightOn && !WeakLight && !flickeringDark;
    /// <summary>Güvenli bir yerde (onarılmış yer, dükkân) ve pil şarj oluyor.</summary>
    public bool Charging { get; private set; }

    CharacterController controller;
    float pitch, verticalVelocity, shakeTime, shakeStrength, flickerUntil, stepTimer, bobPhase, eyeHeight;
    bool exhausted, flickeringDark, deadWarned;
    float noiseBoost, noiseBoostUntil, fedUntil;

    /// <summary>Bir süre etrafa ses yayar (sandık açmak, kilit zorlamak...). Yakındaki canavarlar gelip bakar.</summary>
    public void MakeNoise(float radius, float seconds)
    {
        noiseBoost = Time.time < noiseBoostUntil ? Mathf.Max(noiseBoost, radius) : radius;
        noiseBoostUntil = Mathf.Max(noiseBoostUntil, Time.time + seconds);
    }
    Color normalColor;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cam == null) cam = GetComponentInChildren<Camera>();
        eyeHeight = standEyeHeight;
        SetupFlashlight();
    }

    Light spill;

    /// <summary>
    /// Fener her zaman "piksel ışık" olarak çizilsin: köyde çok lamba olunca Unity onu
    /// düşük kaliteye düşürüyordu ve fener neredeyse hiç aydınlatmıyordu.
    /// </summary>
    void SetupFlashlight()
    {
        if (flashlight == null) return;
        flashlight.renderMode = LightRenderMode.ForcePixel;
        normalColor = flashlight.color;
        flashlight.shadowNearPlane = 0.4f;
        var go = new GameObject("Fener Yayılımı");
        go.transform.SetParent(flashlight.transform, false);
        spill = go.AddComponent<Light>();
        spill.type = LightType.Spot;
        spill.color = flashlight.color;
        spill.shadows = LightShadows.None;
        spill.renderMode = LightRenderMode.ForcePixel;
    }

    void Update()
    {
        bool playing = GameFlow.IsPlaying && !Frozen;
        if (playing)
        {
            Look();
            Move();
            HandleItems();
            UpdateInteraction();
            if (InputBridge.FlashlightPressed() && flashlight)
            {
                flashlight.enabled = !flashlight.enabled; // pil bitse de zayıf yanar
                AudioManager.Play2D("tik", 0.6f, 0.7f);
            }
        }
        else
        {
            CurrentTarget = null;
            NoiseRadius = 0f;
        }

        UpdateFlashlight();
        UpdateFear();
        UpdateCamera();
    }

    // ---------- Hareket ----------

    void Look()
    {
        Vector2 d = InputBridge.Look() * mouseSensitivity * GameSettings.Sensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -85f, 85f);
    }

    void Move()
    {
        Vector2 input = InputBridge.Move();
        bool moving = input.sqrMagnitude > 0.01f;
        Crouching = InputBridge.Crouch();

        bool wantRun = InputBridge.Run() && moving && !Crouching && !exhausted && input.y > 0.1f;
        if (wantRun)
        {
            Stamina01 -= Time.deltaTime / staminaSeconds * (Time.time < fedUntil ? 0.4f : 1f); // yemek yedikten sonra daha az yorulur
            if (Stamina01 <= 0f) { Stamina01 = 0f; exhausted = true; }
        }
        else
        {
            Stamina01 = Mathf.Min(1f, Stamina01 + Time.deltaTime * staminaRegen / staminaSeconds * (moving ? 0.6f : 1f));
            if (exhausted && Stamina01 > 0.35f) exhausted = false;
        }

        float speed = Crouching ? crouchSpeed : wantRun ? runSpeed : walkSpeed;
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * speed;

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Ses: koşmak uzaktan duyulur, çömelmek neredeyse sessizdir.
        NoiseRadius = !moving ? 0f : Crouching ? 3f : wantRun ? 30f : 11f;
        if (Time.time < noiseBoostUntil) NoiseRadius = Mathf.Max(NoiseRadius, noiseBoost);

        if (moving && controller.isGrounded)
        {
            float interval = Crouching ? 0.75f : wantRun ? 0.32f : 0.5f;
            bobPhase += Time.deltaTime / interval * Mathf.PI;
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                stepTimer = interval;
                AudioManager.Play2D("adim" + Random.Range(1, 4), Crouching ? 0.15f : wantRun ? 0.55f : 0.35f, Random.Range(0.9f, 1.1f));
            }
        }
    }

    public void Teleport(Vector3 pos, float rotY)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, rotY, 0f));
        controller.enabled = true;
        verticalVelocity = 0f;
        pitch = 0f;
    }

    // ---------- Kamera ----------

    void UpdateCamera()
    {
        float targetEye = Crouching ? crouchEyeHeight : standEyeHeight;
        eyeHeight = Mathf.Lerp(eyeHeight, targetEye, Time.deltaTime * 8f);

        Vector3 pos = new Vector3(0f, eyeHeight, 0f);
        if (NoiseRadius > 0f) pos += new Vector3(Mathf.Cos(bobPhase) * 0.03f, Mathf.Abs(Mathf.Sin(bobPhase)) * 0.045f, 0f);

        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            pos += Random.insideUnitSphere * shakeStrength;
        }
        // Çok korkunca hafif titreme
        pos += Random.insideUnitSphere * Mathf.Max(0f, Fear - 0.6f) * 0.015f;

        if (!Frozen)
        {
            cam.transform.localPosition = pos;
            cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    public void Shake(float seconds, float strength = 0.08f)
    {
        shakeTime = Mathf.Max(shakeTime, seconds);
        shakeStrength = strength;
    }

    // ---------- Fener ----------

    void UpdateFlashlight()
    {
        if (flashlight == null) return;
        var gm = GameManager.Instance;
        bool strong = gm.StrongFlashlight;
        flashlight.range = strong ? bigRange : basicRange;
        flashlight.spotAngle = strong ? bigAngle : basicAngle;
        float baseIntensity = strong ? bigIntensity : basicIntensity;

        // Güvenli yerde (onarılmış yerler, dükkân) pil yavaşça %60'a kadar dolar ve harcanmaz.
        bool safeSpot = GameFlow.IsPlaying && (SafeZone.At(transform.position) != null || ShopCounter.Near(transform.position));
        Charging = safeSpot && gm.Battery < gm.safeChargeCap;
        if (safeSpot)
        {
            gm.ChargeAtSafeSpot(Time.deltaTime);
        }
        else if (flashlight.enabled && GameFlow.IsPlaying)
        {
            gm.DrainBattery(Time.deltaTime);
            if (gm.Battery <= 0f && !deadWarned)
            {
                deadWarned = true;
                GameHUD.Show(Loc.T("Fenerin pili bitti! Işık artık çok zayıf, canavarı kaçıramaz.\nPil bul, dükkândan al ya da güvenli bir yerde bekle.",
                                   "Your flashlight battery is dead! The light is very weak now and won't scare the monster.\nFind or buy a battery, or wait in a safe place."), 5f);
            }
        }
        if (gm.Battery > 0f) deadWarned = false;

        float battery01 = gm.Battery / 100f;
        if (gm.Battery <= 0f)
        {
            // Zayıf fener: kısa menzil, turuncu, sürekli titrer.
            flashlight.range = weakRange;
            flashlight.color = weakColor;
            float noise = Mathf.PerlinNoise(Time.time * 7f, 0.3f);
            bool drop = Random.value < 0.05f;
            flashlight.intensity = weakIntensity * (drop ? 0.1f : Mathf.Lerp(0.35f, 1f, noise));
            flickeringDark = true;
        }
        else
        {
            // Pil azken ve canavar yakınken titrer, pil azaldıkça kararır.
            flashlight.color = normalColor;
            float dim = Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(battery01 * 3f));
            bool flicker = Time.time < flickerUntil || (battery01 < 0.15f && Random.value < 0.04f);
            float f = flicker ? (Random.value < 0.3f ? 0.05f : Random.Range(0.4f, 1f)) : 1f;
            flashlight.intensity = baseIntensity * dim * f;
            flickeringDark = f < 0.3f; // söndüğü kısa anda canavarı korkutmaz
        }
        if (GameFlow.State == FlowState.MainMenu || GameFlow.State == FlowState.Story) flashlight.intensity = 0f;

        if (spill != null)
        {
            spill.enabled = flashlight.enabled;
            spill.spotAngle = spillAngle;
            spill.color = flashlight.color;
            spill.range = gm.Battery <= 0f ? weakRange * 0.6f : spillRange;
            spill.intensity = spillIntensity * (baseIntensity > 0f ? flashlight.intensity / baseIntensity : 0f);
        }
    }

    public void Flicker(float seconds) => flickerUntil = Mathf.Max(flickerUntil, Time.time + seconds);

    /// <summary>Fener açıkken bu nokta ışık konisinin içinde mi (ve arada engel yok mu)?</summary>
    public bool IsLighting(Vector3 point)
    {
        if (!FlashlightOn) return false;
        Vector3 from = flashlight.transform.position;
        Vector3 to = point - from;
        if (to.magnitude > flashlight.range) return false;
        if (Vector3.Angle(flashlight.transform.forward, to) > flashlight.spotAngle * 0.5f) return false;
        return !Physics.Raycast(from, to.normalized, to.magnitude - 0.5f, ~0, QueryTriggerInteraction.Ignore);
    }

    /// <summary>Oyuncu bu noktaya bakıyor mu (görüş açısında ve arada engel yok)?</summary>
    public bool IsLookingAt(Vector3 point, float maxAngle = 28f)
    {
        Vector3 from = cam.transform.position;
        Vector3 to = point - from;
        if (Vector3.Angle(cam.transform.forward, to) > maxAngle) return false;
        return !Physics.Raycast(from, to.normalized, to.magnitude - 0.5f, ~0, QueryTriggerInteraction.Ignore);
    }

    // ---------- Korku ----------

    void UpdateFear()
    {
        float target = 0f;
        foreach (var m in Monster.All)
        {
            float d = Vector3.Distance(m.transform.position, transform.position);
            float f = Mathf.InverseLerp(30f, 4f, d);
            if (m.IsChasing) f = Mathf.Max(f, 0.75f);
            target = Mathf.Max(target, f);
            if (d < 10f) Flicker(0.15f);
        }
        Fear = Mathf.MoveTowards(Fear, target, Time.deltaTime * (target > Fear ? 1.5f : 0.3f));
        if (AudioManager.Instance) AudioManager.Instance.SetFear(GameFlow.IsPlaying ? Fear : 0f);
    }

    // ---------- Etkileşim ve eşyalar ----------

    HouseVolume currentHouse;
    float outsideWarnTimer;

    /// <summary>Ev içi: dışarıda canavar dolaşırsa uyarır; evden çıkınca kapıdaki canavarlar uzaklaşır.</summary>
    void UpdateHouse()
    {
        var h = HouseVolume.At(transform.position);
        if (currentHouse != null && h == null) Monster.PlayerLeftHouse(transform.position);
        currentHouse = h;
        if (h == null || !GameFlow.IsPlaying) return;
        outsideWarnTimer -= Time.deltaTime;
        if (outsideWarnTimer > 0f) return;
        foreach (var m in Monster.All)
        {
            float d = Vector3.Distance(m.transform.position, transform.position);
            if (d < 24f && !m.IsChasing)
            {
                outsideWarnTimer = 25f;
                AudioManager.PlayAt("canavar_adim", m.transform.position, 0.9f, 30f, 0.85f);
                GameHUD.Toast(Loc.T("Dışarıda ağır ayak sesleri... Bir süre bekle ya da başka kapıdan çık.",
                                    "Heavy footsteps outside... Wait a while or leave through another door."), 5f);
                break;
            }
        }
    }

    void UpdateInteraction()
    {
        UpdateHouse();
        CurrentTarget = null;
        var ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out var hit, interactDistance, ~0, QueryTriggerInteraction.Collide))
            CurrentTarget = hit.collider.GetComponentInParent<IInteractable>();
        if (CurrentTarget != null && string.IsNullOrEmpty(CurrentTarget.Prompt)) CurrentTarget = null;

        if (CurrentTarget != null && InputBridge.InteractPressed())
            CurrentTarget.Interact(this);
    }

    void HandleItems()
    {
        var owned = GameManager.Instance.OwnedItems();
        int n = InputBridge.NumberPressed();
        if (n >= 0 && n < owned.Count) SelectedSlot = n;
        float s = InputBridge.Scroll();
        if (s != 0f && owned.Count > 0) SelectedSlot = (SelectedSlot - (int)s + owned.Count) % owned.Count;
        if (owned.Count > 0) SelectedSlot = Mathf.Clamp(SelectedSlot, 0, owned.Count - 1);

        if (!InputBridge.UsePressed()) return;
        if (owned.Count == 0) { GameHUD.Show(Loc.T("Kullanacak eşyan yok. Dükkândan alabilirsin.", "You have no items to use. You can buy some at the shop."), 2.5f); return; }
        UseItem(owned[SelectedSlot]);
    }

    void UseItem(ItemType t)
    {
        var gm = GameManager.Instance;
        var info = ItemDB.Get(t);
        if (!info.usable)
        {
            GameHUD.Show(Loc.T($"{info.name} onarımlarda kendiliğinden kullanılır.", $"{info.name} is used automatically in repairs."), 2.5f);
            return;
        }

        switch (t)
        {
            case ItemType.Tuzak:
            case ItemType.TuzakIp:
                Vector3 p = transform.position + transform.forward * 1.6f;
                p = Shapes.OnGround(p);
                if (SafeZone.At(p) != null) { GameHUD.Show(Loc.T("Burada canavar yok, tuzağı karanlığa kur.", "No monsters come here. Set the trap out in the dark."), 2.5f); return; }
                PlacedTrap.Create(t, p, transform.eulerAngles.y + (t == ItemType.TuzakIp ? 0f : Random.Range(0f, 360f)));
                AudioManager.Play2D("kapan", 0.3f, 1.4f);
                GameHUD.Show(Loc.T(info.name + " kuruldu.", info.name + " placed."), 2f);
                break;

            case ItemType.Pil:
            case ItemType.PilKucuk:
                if (gm.Battery >= 99.5f) { GameHUD.Show(Loc.T("Fenerin pili zaten dolu.", "Your flashlight is already full."), 2f); return; }
                if (t == ItemType.Pil) gm.RechargeBattery(); else gm.AddBattery(50f);
                AudioManager.Play2D("tik", 0.8f, 0.8f);
                GameHUD.Show(t == ItemType.Pil ? Loc.T("Fenerin pili doldu.", "Flashlight recharged.")
                                               : Loc.T($"Fenerin pili %{Mathf.RoundToInt(gm.Battery)} oldu.", $"Flashlight battery is now {Mathf.RoundToInt(gm.Battery)}%."), 2f);
                break;

            case ItemType.Tutsu:
                int fled = 0;
                foreach (var m in Monster.All)
                    if (Vector3.Distance(m.transform.position, transform.position) < 18f) { m.Stun(1.5f, false); m.RetreatFar(); fled++; }
                foreach (var h in RegionHaunt.All.ToArray())
                    if (Vector3.Distance(h.transform.position, transform.position) < 22f) { h.Repel(); fled++; }
                AudioManager.Play2D("fisilti", 0.6f, 0.6f);
                GameHUD.Show(fled > 0 ? Loc.T("Tütsünün dumanı yayıldı... Bir şey çığlık atarak uzaklaştı.", "The incense smoke spread... Something fled, screaming.") : Loc.T("Tütsü yandı. Etrafta kaçıracak bir şey yoktu.", "The incense burned. There was nothing around to drive away."), 3f);
                break;

            case ItemType.Mum:
                if (!gm.HasItem(ItemType.Kibrit)) { GameHUD.Show(Loc.T("Mumu yakmak için kibrit lazım.", "You need matches to light the candle."), 2.5f); return; }
                gm.RemoveItem(ItemType.Kibrit, 1);
                PlacedCandle.Create(Shapes.OnGround(transform.position + transform.forward * 0.9f));
                AudioManager.Play2D("tik", 0.6f, 1.6f);
                GameHUD.Show(Loc.T("Mumu yaktın. Işığı sönene kadar burası güvenli.", "You lit the candle. This spot is safe until it burns out."), 3f);
                break;

            case ItemType.Yiyecek:
                Stamina01 = 1f;
                exhausted = false;
                fedUntil = Time.time + 30f;
                AudioManager.Play2D("topla", 0.6f, 0.7f);
                GameHUD.Show(Loc.T("Karnını doyurdun. Nefesin yerine geldi.", "You ate. Your breath is back."), 2.5f);
                break;

            case ItemType.IlkYardim:
                if (gm.Health >= gm.maxHealth) { GameHUD.Show(Loc.T("Canın zaten dolu.", "Your hearts are already full."), 2f); return; }
                gm.Heal(1);
                GameHUD.Show(Loc.T("+1 can", "+1 heart"), 2f);
                break;
        }
        gm.RemoveItem(t, 1);
    }
}
