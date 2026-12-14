using UnityEngine;

/// <summary>Işığı mum/fener gibi titretir.</summary>
public class LightFlicker : MonoBehaviour
{
    public float amount = 0.25f;
    public float speed = 6f;
    Light lt;
    float baseIntensity, seed;

    void Start()
    {
        lt = GetComponent<Light>();
        if (lt) baseIntensity = lt.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        if (lt == null) return;
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        lt.intensity = baseIntensity * (1f - amount + n * amount * 2f);
    }
}
