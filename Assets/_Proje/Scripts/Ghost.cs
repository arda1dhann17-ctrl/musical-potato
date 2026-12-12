using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Köyde süzülen hayalet. Duvarlardan geçer, oyuncuyu fark edince kovalar.
/// Fenerle uzun süre üstüne tutulursa kaçar. Yakalarsa oyuncuyu korkutur ve
/// erzaklarının bir kısmını etrafa saçar.
/// </summary>
public class Ghost : MonoBehaviour
{
    public static readonly List<Ghost> All = new List<Ghost>();

    public float wanderSpeed = 1.2f;
    public float chaseSpeed = 2.6f;
    public float detectRange = 16f;
    public float catchDistance = 1.3f;
    [Tooltip("Fenerle bu kadar saniye tutulursa kaçar.")]
    public float repelTime = 1.5f;
    public float fleeDuration = 4f;
    public int stealAmount = 2;
    public float hoverHeight = 1.5f;
    [Tooltip("Hayaletin dolaştığı alanın yarıçapı (merkez: başlangıç noktası).")]
    public float roamRadius = 35f;

    enum State { Wander, Chase, Flee }

    State state = State.Wander;
    PlayerController player;
    Vector3 home;
    Vector3 wanderTarget;
    float exposure;
    float fleeTimer;
    float cooldown;

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        home = transform.position;
        PickWanderTarget();
    }

    void Update()
    {
        if (player == null) return;
        cooldown -= Time.deltaTime;

        Vector3 toPlayer = Flat(player.transform.position - transform.position);
        float dist = toPlayer.magnitude;

        if (dist < 9f) player.Flicker(0.2f);

        bool lit = player.IsLighting(transform.position);
        exposure = lit ? exposure + Time.deltaTime : Mathf.Max(0f, exposure - Time.deltaTime * 0.5f);

        switch (state)
        {
            case State.Wander:
                MoveTowards(wanderTarget, wanderSpeed);
                if (Flat(wanderTarget - transform.position).magnitude < 1f) PickWanderTarget();
                if (dist < detectRange && cooldown <= 0f) state = State.Chase;
                break;

            case State.Chase:
                MoveTowards(player.transform.position, lit ? chaseSpeed * 0.3f : chaseSpeed);
                if (exposure >= repelTime) StartFlee();
                else if (dist > detectRange * 1.5f) state = State.Wander;
                else if (dist < catchDistance && cooldown <= 0f) Scare();
                break;

            case State.Flee:
                MoveTowards(transform.position - toPlayer, chaseSpeed * 1.5f);
                fleeTimer -= Time.deltaTime;
                if (fleeTimer <= 0f) { state = State.Wander; PickWanderTarget(); }
                break;
        }

        // Süzülme ve oyuncuya bakma
        var p = transform.position;
        p.y = hoverHeight + Mathf.Sin(Time.time * 1.7f) * 0.15f;
        transform.position = p;
        if (dist > 0.01f) transform.rotation = Quaternion.LookRotation(toPlayer);
    }

    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 dir = Flat(target - transform.position);
        if (dir.sqrMagnitude < 0.0001f) return;
        transform.position += dir.normalized * speed * Time.deltaTime;
    }

    void StartFlee()
    {
        state = State.Flee;
        fleeTimer = fleeDuration;
        exposure = 0f;
        GameHUD.Show("Hayalet ışıktan kaçtı.", 2f);
    }

    void Scare()
    {
        int lost = GameManager.Instance.TakeSupplies(stealAmount);
        if (lost > 0) GameManager.Instance.ScatterSupplies(player.transform.position, lost);

        GameHUD.Flash();
        player.Shake(0.5f);
        player.Flicker(1.5f);
        GameHUD.Show(lost > 0 ? $"Hayalet seni yakaladı! {lost} erzak etrafa saçıldı." : "Hayalet seni yakaladı!", 3f);

        // Uzak bir yere ışınlan ve bir süre bekle.
        Vector2 r = Random.insideUnitCircle.normalized * 20f;
        transform.position = new Vector3(player.transform.position.x + r.x, hoverHeight, player.transform.position.z + r.y);
        cooldown = 5f;
        state = State.Wander;
        PickWanderTarget();
    }

    void PickWanderTarget()
    {
        Vector2 r = Random.insideUnitCircle * roamRadius;
        wanderTarget = new Vector3(home.x + r.x, hoverHeight, home.z + r.y);
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
}
