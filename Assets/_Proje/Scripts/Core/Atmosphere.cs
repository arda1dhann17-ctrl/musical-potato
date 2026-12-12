using UnityEngine;

/// <summary>
/// Sis, ortam ışığı ve ay ışığı. Parlaklık ayarı bu değerlerin üstüne uygulanır.
/// Değerleri Inspector'dan değiştirerek atmosferi ayarlayabilirsin.
/// </summary>
public class Atmosphere : MonoBehaviour
{
    public static Atmosphere Instance { get; private set; }

    public Color ambient = new Color(0.012f, 0.014f, 0.02f);
    public Color fogColor = new Color(0.012f, 0.014f, 0.018f);
    [Tooltip("Ne kadar büyükse o kadar az uzağı görürsün.")]
    public float fogDensity = 0.075f;
    public Light moon;
    public float moonIntensity = 0.025f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        // Fenerler ve lambalar için daha fazla gerçek zamanlı ışık
        QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, 6);
        QualitySettings.shadowDistance = 45f;
    }

    void Start()
    {
        GameSettings.Apply();
    }

    public void ApplyBrightness(float b)
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambient * (b * b * 1.6f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor * b;
        // Parlaklık arttıkça biraz daha uzağı görürsün
        RenderSettings.fogDensity = fogDensity / Mathf.Lerp(1f, 1.35f, b - 1f);
        if (moon) moon.intensity = moonIntensity * b;
        foreach (var cam in Camera.allCameras) cam.backgroundColor = RenderSettings.fogColor;
    }
}
