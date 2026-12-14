using UnityEngine;

/// <summary>
/// Çiftlikteki sürünen. Kördür: fener onu ne korkutur ne de ona seni gösterir.
/// Ama çok iyi duyar: koşarsan sesin geldiği yere hızla sürünür. Yürürsen yalnızca yakınken, çömelirsen hiç duymaz.
/// </summary>
public class Crawler : RegionHaunt
{
    public float roamSpeed = 1.1f, rushSpeed = 6.2f;
    public float catchDistance = 1.5f;
    Vector3 target;
    bool rushing;
    float sniffTimer, soundTimer;

    void Start()
    {
        target = RandomPointInRegion(0f);
    }

    void Update()
    {
        if (!Active) return;
        var p = Player;
        if (Repelled)
        {
            transform.position = RandomPointInRegion(40f);
            if (body) body.SetActive(false);
            return;
        }
        if (body && !body.activeSelf) body.SetActive(true);

        float dist = Vector3.Distance(p.transform.position, transform.position);
        // Duyma: koşma uzaktan, yürüme yakından duyulur; çömelme duyulmaz
        if (PlayerInRegion(8f) && p.NoiseRadius > 3.5f && dist < p.NoiseRadius * 1.15f)
        {
            if (!rushing)
            {
                AudioManager.PlayAt("hirlama", transform.position + Vector3.up * 0.5f, 0.9f, 35f, 1.7f);
                Introduce("Toprakta bir şey sürünüyor... Gözü yok. Sesini duyuyor! Koşma, çömel.",
                          "Something is crawling in the dirt... It has no eyes. It hears you! Don't run, crouch.");
            }
            rushing = true;
            target = p.transform.position;
            sniffTimer = 2.5f;
        }

        float speed;
        var d = Flat(target - transform.position);
        if (d.magnitude < 0.8f)
        {
            if (rushing) { sniffTimer -= Time.deltaTime; speed = 0f; if (sniffTimer <= 0f) rushing = false; }
            else { target = RandomPointInRegion(0f); speed = 0f; }
        }
        else speed = rushing ? rushSpeed : roamSpeed;

        if (speed > 0f)
        {
            var dir = d.normalized;
            if (Physics.SphereCast(transform.position + Vector3.up * 0.4f, 0.3f, dir, out var hit, 1f, ~0, QueryTriggerInteraction.Ignore)
                && !(hit.collider is TerrainCollider) && hit.collider.GetComponentInParent<PlayerController>() == null)
                dir = Quaternion.Euler(0, 75f, 0) * dir;
            var next = transform.position + dir * speed * Time.deltaTime;
            if (Flat(next - center).magnitude < radius + 8f && SafeZone.At(next) == null)
                transform.position = Shapes.OnGround(next);
            else { rushing = false; target = RandomPointInRegion(0f); }
            Face(transform.position + dir, 10f);
        }

        // Kemik çıtırtıları ve sürtünme
        soundTimer -= Time.deltaTime * Mathf.Max(0.3f, speed);
        if (soundTimer <= 0f)
        {
            soundTimer = 1.2f;
            AudioManager.PlayAt("surunme", transform.position, rushing ? 0.9f : 0.35f, rushing ? 25f : 10f, Random.Range(0.85f, 1.15f));
        }

        if (dist < catchDistance) { rushing = false; Catch(); }
    }
}
