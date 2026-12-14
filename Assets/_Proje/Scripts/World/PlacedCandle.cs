using UnityEngine;

/// <summary>Yere koyulan yanan mum: kısa bir süre küçük bir güvenli bölge olur, sonra erir.</summary>
public class PlacedCandle : MonoBehaviour
{
    public float seconds = 90f;
    Light flame;
    SafeZone zone;
    float left, baseIntensity;
    Transform body, tip;

    public static PlacedCandle Create(Vector3 groundPos)
    {
        var m = GameManager.Materials;
        var root = new GameObject("Mum").transform;
        root.position = groundPos;

        // Küçük bir tabak, mum ve alev
        Shapes.Cyl(root, new Vector3(0, 0.01f, 0), 0.16f, 0.02f, m.metal);
        var body = Shapes.Cyl(root, new Vector3(0, 0.1f, 0), 0.06f, 0.18f, m.cloth).transform;
        var tip = Shapes.Ball(root, new Vector3(0, 0.22f, 0), new Vector3(0.025f, 0.05f, 0.025f), m.gold).transform;

        var c = root.gameObject.AddComponent<PlacedCandle>();
        c.body = body;
        c.tip = tip;
        c.flame = Shapes.PointLight(root, new Vector3(0, 0.35f, 0), new Color(1f, 0.72f, 0.38f), 6f, 1.6f);
        c.baseIntensity = c.flame.intensity;
        c.zone = root.gameObject.AddComponent<SafeZone>();
        c.zone.holdsInSiege = true;
        c.zone.radius = 3.5f;
        c.left = c.seconds;
        return c;
    }

    void Update()
    {
        left -= Time.deltaTime;
        float t = Mathf.Clamp01(left / seconds);
        flame.intensity = baseIntensity * Mathf.Lerp(0.5f, 1f, t) * Mathf.Lerp(0.8f, 1.1f, Mathf.PerlinNoise(Time.time * 5f, 0f));
        float half = Mathf.Lerp(0.02f, 0.09f, t); // mum eriyerek kısalır
        if (body) { body.localScale = new Vector3(0.06f, half, 0.06f); body.localPosition = new Vector3(0, 0.01f + half, 0); }
        if (tip) tip.localPosition = new Vector3(0, 0.04f + 2f * half, 0);
        if (left <= 0f) Destroy(gameObject);
    }
}
