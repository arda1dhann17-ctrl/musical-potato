using UnityEngine;

/// <summary>
/// Mezarlıktaki ağlayan kadın. Ona bakarken kıpırdamaz ve ağlar.
/// Gözünü ayırdığın an ağlaması kesilir ve hızla sana yaklaşır. Fener işe yaramaz; tütsü onu kaçırır.
/// </summary>
public class WeepingWoman : RegionHaunt
{
    public float speed = 4.2f;
    public float catchDistance = 1.3f;
    public AudioSource cry;
    Vector3 home;
    bool seenOnce;

    void Start()
    {
        home = transform.position;
        if (cry == null) cry = gameObject.AddComponent<AudioSource>();
        AudioManager.Setup3D(cry, 28f);
        cry.clip = AudioManager.Clip("aglama");
        cry.loop = true;
        cry.volume = 0.7f;
        cry.Play();
    }

    Vector3 Chest => transform.position + Vector3.up * 1.3f;

    void Update()
    {
        if (!Active) { if (cry) cry.volume = 0f; return; }
        var p = Player;
        if (Repelled)
        {
            cry.volume = 0f;
            transform.position = home;
            return;
        }
        if (body && !body.activeSelf && !p.IsLookingAt(Chest, 50f)) body.SetActive(true);

        bool seen = body && body.activeSelf && p.IsLookingAt(Chest, 40f);
        float dist = Vector3.Distance(p.transform.position, transform.position);
        if (seen && dist < 25f && !seenOnce)
        {
            seenOnce = true;
            Introduce("Ağlayan bir kadın... Sen ona baktıkça kıpırdamıyor. Gözünü ondan ayırma.",
                      "A weeping woman... She doesn't move while you look at her. Don't take your eyes off her.");
        }

        bool moving = false;
        if (!seen)
        {
            Vector3 goal = PlayerInRegion(4f) ? p.transform.position : home;
            var d = Flat(goal - transform.position);
            if (d.magnitude > 0.3f)
            {
                moving = true;
                float sp = PlayerInRegion(4f) ? speed : speed * 0.5f;
                transform.position = Shapes.OnGround(transform.position + d.normalized * Mathf.Min(d.magnitude, sp * Time.deltaTime));
                Face(goal, 8f);
            }
        }
        // Hareket ederken susar: sessizlik tehlike demek
        cry.volume = Mathf.MoveTowards(cry.volume, moving ? 0f : 0.7f, Time.deltaTime * 2f);

        if (dist < catchDistance && PlayerInRegion(4f))
        {
            Catch();
            transform.position = home;
        }
    }
}
