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
        // Fenerler ve lambalar için gerçek zamanlı ışık (telefonda daha az)
        GameSettings.ApplyQuality();
    }

    void Start()
    {
        GameSettings.Apply();
    }

    public void ApplyBrightness(float b)
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambient * (b * b * 1.6f);
        // Gökyüzü yansıması kapalı: zemin ve eşyalar karanlıkta parlamasın, fener fark edilsin.
        RenderSettings.skybox = null;
        RenderSettings.reflectionIntensity = 0.15f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor * b;
        // Parlaklık arttıkça biraz daha uzağı görürsün
        // (0.8: fenerin aydınlattığı yerler sisin içinde kaybolmasın)
        RenderSettings.fogDensity = fogDensity * 0.8f / Mathf.Lerp(1f, 1.35f, b - 1f);
        if (moon) moon.intensity = moonIntensity * b;
        foreach (var cam in Camera.allCameras) cam.backgroundColor = RenderSettings.fogColor;
    }
}
