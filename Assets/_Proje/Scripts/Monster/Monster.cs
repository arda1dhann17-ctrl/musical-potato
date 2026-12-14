using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Köyün canavarı. Karanlıkta dolaşır, sesleri duyar, arkandan sinsice yaklaşır.
/// Başta sadece FENER ışığı onu durdurur: ışığı üstüne tutunca donar ve karanlığa çekilir,
/// kovalarken uzun süre tutarsan sendeler. Fenersiz bakmak onu durdurmaz, aksine yaklaşır.
/// Birkaç onarımdan sonra (GameManager.lightResistAfter) ışığa alışır: fener artık onu durdurmaz;
/// tütsü, tuzak ve ışıklı güvenli yerler gerekir. Uzun çimenlikte çömelip fenerini kapatan oyuncuyu göremez.
/// Sinsice yaklaşırken ayak sesi çıkarmaz. Işıklı güvenli bölgelere giremez.
/// </summary>
public class Monster : MonoBehaviour
{
    public static readonly List<Monster> All = new List<Monster>();

    public MonsterRig rig;

    [Header("Hız")]
    public float roamSpeed = 1.5f;
    public float stalkSpeed = 2.4f;
    public float chaseSpeed = 5.0f;
    public float retreatSpeed = 4.5f;

    [Header("Algı")]
    [Tooltip("Fenerin açıksa seni bu mesafeden görür.")]
    public float sightRangeLit = 24f;
    [Tooltip("Fenerin kapalıysa seni ancak bu mesafeden görür.")]
    public float sightRangeDark = 9f;
    public float chaseStartDistance = 8f;
    public float catchDistance = 1.5f;
    public float giveUpDistance = 34f;
    [Tooltip("Fenerle bu kadar saniye tutulursa sendeler ve kaçar.")]
    public float lightToStagger = 2.2f;
    [Tooltip("Haritada dolaştığı alanın yarıçapı.")]
    public float roamRadius = 105f;

    enum State { Roam, Investigate, Stalk, Watch, Chase, Retreat, Stunned }

    State state = State.Roam;
    PlayerController player;
    Vector3 target;
    float stateTimer, exposure, lostTimer, cooldown, stepTimer, howlTimer, avoidTimer, litTimer, darkTimer;
    int avoidSign = 1;
    AudioSource breath;
    static float stingerCooldown;

    public bool IsChasing => state == State.Chase;
    Vector3 Chest => transform.position + Vector3.up * 1.4f;
    Vector3 Head => rig != null && rig.head != null ? rig.head.position : transform.position + Vector3.up * 2.3f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { All.Clear(); stingerCooldown = 0f; }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Start()
    {
        if (rig == null) rig = GetComponent<MonsterRig>();
        player = GameFlow.Instance != null ? GameFlow.Instance.player : FindAnyObjectByType<PlayerController>();
        breath = GetComponent<AudioSource>();
        if (breath == null) breath = gameObject.AddComponent<AudioSource>();
        AudioManager.Setup3D(breath, 10f);
        breath.clip = AudioManager.Clip("nefes");
        breath.loop = true;
        breath.volume = 0.4f;
        breath.pitch = Random.Range(0.85f, 1.05f);
        breath.Play();
        howlTimer = Random.Range(30f, 70f);
        transform.position = Shapes.OnGround(transform.position);
        PickRoamTarget();
    }

    void Update()
    {
        if (player == null) return;
        if (Jumpscare.Active) { rig?.Animate(0f, false, false, false, null); return; }
        if (Time.deltaTime <= 0f) return; // oyun duraklatıldı / dükkân açık

        float dt = Time.deltaTime;
        cooldown -= dt;
        stateTimer += dt;
        stingerCooldown -= dt;

        bool hunting = GameFlow.IsPlaying;
        Vector3 toPlayer = Flat(player.transform.position - transform.position);
        float dist = toPlayer.magnitude;

        bool resistant = GameManager.Instance != null && GameManager.Instance.MonstersLightResistant;
        bool lit = hunting && player.IsLighting(Chest);
        bool scaredByLight = lit && !resistant && player.LightScares; // zayıf (pili bitmiş) fener korkutmaz
        bool hidden = hunting && player.HiddenInGrass;
        bool canSee = hunting && !hidden && dist < (player.FlashlightOn ? sightRangeLit : sightRangeDark) && HasLineOfSight();
        bool watched = hunting && dist < 32f && player.IsLookingAt(Chest) && HasLineOfSight();

        foreach (var trap in PlacedTrap.All.ToArray())
            if (trap.Touches(transform.position)) trap.Trigger(this);

        float speed = 0f;
        switch (state)
        {
            case State.Roam:
            case State.Investigate:
                speed = state == State.Roam ? roamSpeed : stalkSpeed;
                if (ArrivedAt(target))
                {
                    if (state == State.Investigate && stateTimer < 3f) speed = 0f; // etrafı dinler
                    else { state = State.Roam; PickRoamTarget(); }
                }
                if (!hunting) break;
                if (cooldown <= 0f && dist < player.NoiseRadius) { Investigate(player.transform.position); }
                if (cooldown <= 0f && canSee && dist < chaseStartDistance) StartChase();
                else if (cooldown <= 0f && canSee && !scaredByLight && dist < 30f) SetState(State.Stalk);
                break;

            case State.Stalk:
                // Fenersiz bakılırsa durmaz: doğrudan üstüne yürür. Yoksa arkana dolanmaya çalışır.
                speed = watched ? stalkSpeed * 1.25f : stalkSpeed;
                target = watched ? player.transform.position : player.transform.position - player.transform.forward * 5f;
                if (!hunting || dist > 40f) { SetState(State.Roam); PickRoamTarget(); }
                else if (hidden) { Investigate(player.transform.position + RandomOffset(5f)); cooldown = 4f; }
                else if (dist < chaseStartDistance) StartChase();
                else if (scaredByLight) { litTimer = 0f; darkTimer = 0f; SetState(State.Watch); }
                else if (lit && dist < 18f) StartChase(); // ışığa alışmış: fener onu kızdırır
                break;

            case State.Watch:
                speed = 0f; // Fener ışığında donar
                if (scaredByLight) { litTimer += dt; darkTimer = 0f; } else darkTimer += dt;
                if (dist < 6f) StartChase();
                else if (litTimer > 1.3f) RetreatFar();               // ışıkta yeterince kaldı: kaçar
                else if (darkTimer > 0.6f)                            // ışık çekildi: kaldığı yerden devam
                {
                    if (dist < 14f) StartChase(); else SetState(State.Stalk);
                }
                break;

            case State.Chase:
                target = player.transform.position;
                speed = scaredByLight ? chaseSpeed * 0.35f : lit ? chaseSpeed * 0.9f : chaseSpeed;
                if (scaredByLight) exposure += dt * (GameManager.Instance.StrongFlashlight ? 1.5f : 1f);
                else exposure = Mathf.Max(0f, exposure - dt * 0.5f);

                if (!hunting) { SetState(State.Roam); break; }
                if (exposure >= lightToStagger)
                {
                    exposure = 0f;
                    AudioManager.PlayAt("hirlama", Head, 1f, 40f, 1.4f);
                    GameHUD.Show(Loc.T("Canavar ışıktan sendeledi ve geri çekildi!", "The light made the monster stagger back!"), 2.5f);
                    Stun(1.4f, false);
                    break;
                }
                if (SafeZone.At(player.transform.position, 1f) != null) { RetreatFar(); break; }
                if (hidden && dist > 3.5f)
                {
                    // Çimenliğe saklandı: izini kaybeder, yakınlarda arar
                    Investigate(player.transform.position + RandomOffset(6f));
                    cooldown = 5f;
                    GameHUD.Show(Loc.T("Çimenlerin arasında saklandın... Kıpırdama.", "You hid in the grass... Don't move."), 3f);
                    break;
                }
                if (dist > giveUpDistance) lostTimer += dt; else lostTimer = 0f;
                if (lostTimer > 3f) { SetState(State.Roam); PickRoamTarget(); cooldown = 6f; }
                if (dist < catchDistance) { Jumpscare.Instance.Begin(this); return; }
                break;

            case State.Retreat:
                speed = retreatSpeed;
                target = transform.position - toPlayer.normalized * 10f;
                if (stateTimer > 3f && (!hunting || !scaredByLight))
                {
                    TeleportFar();
                    SetState(State.Roam);
                    PickRoamTarget();
                    cooldown = 12f;
                }
                break;

            case State.Stunned:
                speed = 0f;
                if (stateTimer > stunDuration) RetreatFar();
                break;
        }

        if (speed > 0f) MoveTowards(target, speed);
        if (dist > 0.01f && (state == State.Watch || state == State.Stunned))
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toPlayer), dt * 3f);

        UpdateAudio(speed, dist, hunting);
        rig?.Animate(speed / chaseSpeed, state == State.Chase, state == State.Stunned, state == State.Watch,
                     hunting && dist < 35f ? player.cam.transform : null);
    }

    float stunDuration;

    public void Stun(float seconds, bool trapped)
    {
        stunDuration = seconds;
        SetState(State.Stunned);
        if (trapped) AudioManager.PlayAt("hirlama", Head, 1f, 50f, 1.2f);
    }

    public void RetreatFar()
    {
        SetState(State.Retreat);
        exposure = 0f;
    }

    void StartChase()
    {
        if (state == State.Chase) return;
        SetState(State.Chase);
        lostTimer = 0f;
        AudioManager.PlayAt("hirlama", Head, 1f, 40f);
        if (stingerCooldown <= 0f)
        {
            AudioManager.Play2D("gerilim", 0.8f);
            stingerCooldown = 20f;
        }
        player.Shake(0.3f, 0.05f);
    }

    void Investigate(Vector3 p)
    {
        if (state == State.Investigate && Vector3.Distance(p, target) < 5f) return;
        SetState(State.Investigate);
        target = p;
    }

    void SetState(State s)
    {
        state = s;
        stateTimer = 0f;
    }

    // ---------- Hareket ----------

    void MoveTowards(Vector3 to, float speed)
    {
        Vector3 dir = Flat(to - transform.position);
        if (dir.sqrMagnitude < 0.04f) return;
        dir.Normalize();

        // Engellerin etrafından dolaş
        avoidTimer -= Time.deltaTime;
        if (Blocked(dir))
        {
            bool found = false;
            foreach (float a in new[] { 35f, 70f, 105f, 140f })
            {
                for (int k = 0; k < 2 && !found; k++)
                {
                    int sign = k == 0 ? avoidSign : -avoidSign;
                    var d2 = Quaternion.Euler(0f, a * sign, 0f) * dir;
                    if (!Blocked(d2)) { dir = d2; avoidSign = sign; avoidTimer = 0.6f; found = true; }
                }
                if (found) break;
            }
            if (!found) dir = -dir;
        }

        Vector3 next = transform.position + dir * speed * Time.deltaTime;
        // Kovalamıyorsa evlere girmez (içeride burun buruna gelmeyelim)
        if (state != State.Chase && HouseVolume.At(next, 0.3f) != null && HouseVolume.At(transform.position) == null)
        {
            if (state == State.Investigate) { SetState(State.Roam); }
            PickRoamTarget();
            return;
        }
        if (SafeZone.At(next) != null)
        {
            if (state == State.Chase || state == State.Stalk) RetreatFar();
            else PickRoamTarget();
            return;
        }
        transform.position = GroundAt(next);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 6f);
    }

    bool Blocked(Vector3 dir)
    {
        if (!Physics.SphereCast(Chest, 0.4f, dir, out var hit, 1.6f, ~0, QueryTriggerInteraction.Ignore)) return false;
        if (hit.collider is TerrainCollider) return false;
        if (hit.collider.GetComponentInParent<PlayerController>() != null) return false;
        // Oyuncunun peşindeyken kapalı kapıya yüklenir ve sonunda kırıp açar
        var door = hit.collider.GetComponentInParent<Door>();
        if (door != null && (state == State.Chase || state == State.Stalk || state == State.Investigate)
            && Vector3.Distance(player.transform.position, transform.position) < 25f)
            door.MonsterPush(Time.deltaTime);
        return true;
    }

    /// <summary>Yerin yüksekliği: arazi ya da ev zemini gibi üstüne basılabilen yüzey (evlere girebilsin diye).</summary>
    static Vector3 GroundAt(Vector3 p)
    {
        var g = Shapes.OnGround(p);
        if (Physics.Raycast(new Vector3(p.x, Mathf.Max(p.y, g.y) + 1.2f, p.z), Vector3.down, out var hit, 3f, ~0, QueryTriggerInteraction.Ignore)
            && hit.collider.GetComponentInParent<PlayerController>() == null && hit.point.y > g.y)
            return new Vector3(p.x, hit.point.y, p.z);
        return g;
    }

    /// <summary>Bir ev olayı canavarı belirli bir yere çağırır; oradan oyuncuyu aramaya başlar.</summary>
    public void Summon(Vector3 at, Vector3 searchAround)
    {
        transform.position = GroundAt(at);
        cooldown = 0f;
        Investigate(searchAround);
    }

    /// <summary>
    /// Oyuncu bir evden çıktı: kovalamayan ve kapıya yakın canavarlar uzaklaşır,
    /// birkaç saniye de kovalamaya başlamazlar. Her çıkış çaresiz bir ölüm olmasın.
    /// </summary>
    public static void PlayerLeftHouse(Vector3 at)
    {
        foreach (var m in All)
        {
            m.cooldown = Mathf.Max(m.cooldown, 4f);
            if (m.state == State.Chase) continue;
            if (Vector3.Distance(m.transform.position, at) < 18f) { m.TeleportFar(); m.SetState(State.Roam); m.PickRoamTarget(); }
        }
    }

    bool ArrivedAt(Vector3 p) => Flat(p - transform.position).magnitude < 1.5f;

    void PickRoamTarget()
    {
        Vector3 c;
        if (player != null && Random.value < 0.55f)
        {
            // Oyuncunun yakınlarına doğru dolaş
            Vector2 r = Random.insideUnitCircle.normalized * Random.Range(18f, 40f);
            c = player.transform.position + new Vector3(r.x, 0f, r.y);
        }
        else
        {
            Vector2 r = Random.insideUnitCircle * roamRadius;
            c = new Vector3(r.x, 0f, r.y);
        }
        if (c.magnitude > roamRadius) c = c.normalized * roamRadius;
        if (SafeZone.At(c, 2f) != null) c += (c - SafeZone.At(c, 2f).transform.position).normalized * 15f;
        var hv = HouseVolume.At(c, 3f);
        if (hv != null) c += (c - hv.transform.position).normalized * 10f;
        target = c;
        stateTimer = 0f;
    }

    /// <summary>Oyuncunun göremeyeceği uzak bir yere ışınlanır.</summary>
    public void TeleportFar()
    {
        if (player == null) return;
        for (int i = 0; i < 20; i++)
        {
            Vector2 r = Random.insideUnitCircle.normalized * Random.Range(45f, 75f);
            var p = player.transform.position + new Vector3(r.x, 0f, r.y);
            if (p.magnitude > roamRadius || SafeZone.At(p, 3f) != null) continue;
            p = Shapes.OnGround(p);
            if (player.IsLookingAt(p + Vector3.up * 1.4f, 40f)) continue;
            transform.position = p;
            return;
        }
    }

    bool HasLineOfSight()
    {
        Vector3 from = Head;
        Vector3 to = player.cam.transform.position;
        if (!Physics.Linecast(from, to, out var hit, ~0, QueryTriggerInteraction.Ignore)) return true;
        return hit.collider.GetComponentInParent<PlayerController>() != null;
    }

    // ---------- Ses ----------

    void UpdateAudio(float speed, float dist, bool hunting)
    {
        // Sinsice yaklaşırken nefesini tutar; nefesi ancak çok yakından duyulur.
        float targetVol = state == State.Chase ? 0.9f : state == State.Stalk || state == State.Watch ? 0.12f : 0.25f;
        breath.volume = Mathf.MoveTowards(breath.volume, targetVol, Time.deltaTime);

        // Ayak sesleri: Stalk sırasında hiç yok, dolaşırken kısık ve kısa menzilli, kovalarken yüksek.
        if (speed > 0.2f && state != State.Stalk && state != State.Retreat)
        {
            stepTimer -= Time.deltaTime * speed;
            if (stepTimer <= 0f)
            {
                stepTimer = 1.6f;
                bool chase = state == State.Chase;
                if (chase || Random.value < 0.6f)
                    AudioManager.PlayAt("canavar_adim", transform.position, chase ? 0.85f : 0.25f, chase ? 20f : 11f, Random.Range(0.8f, 1.05f));
            }
        }

        // Ara sıra uzaklardan gelen uluma
        howlTimer -= Time.deltaTime;
        if (howlTimer <= 0f)
        {
            howlTimer = Random.Range(45f, 100f);
            if (dist > 25f) AudioManager.PlayAt("hirlama", Head, 0.8f, 110f, Random.Range(0.55f, 0.7f));
        }
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    static Vector3 RandomOffset(float r)
    {
        var c = Random.insideUnitCircle * r;
        return new Vector3(c.x, 0f, c.y);
    }
}
