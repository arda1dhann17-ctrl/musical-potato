using UnityEngine;

/// <summary>Ses, fare hassasiyeti ve parlaklık ayarları. PlayerPrefs'te saklanır.</summary>
public static class GameSettings
{
    const string KeyVolume = "ayar_ses";
    const string KeySensitivity = "ayar_hassasiyet";
    const string KeyBrightness = "ayar_parlaklik";
    const string KeyTouch = "ayar_kontrol_telefon";
    const string KeyLanguage = "ayar_dil";

    /// <summary>Dil değişince haber verir (tabelalar vb. güncellensin diye).</summary>
    public static event System.Action LanguageChanged;

    /// <summary>0 = Türkçe, 1 = English. İlk açılışta bilgisayarın diline göre seçilir.</summary>
    public static int Language
    {
        get => PlayerPrefs.GetInt(KeyLanguage, Application.systemLanguage == SystemLanguage.Turkish ? 0 : 1);
        set
        {
            if (value == Language) return;
            PlayerPrefs.SetInt(KeyLanguage, value);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }
    }

    /// <summary>
    /// Telefon desteği şimdilik KAPALI (sonra açılacak). true yapınca oyunun başında
    /// BİLGİSAYAR / TELEFON seçimi ve dokunmatik kontroller geri gelir.
    /// </summary>
    public static readonly bool PhoneSupport = false;

    /// <summary>Bu oturumda oyuncu "Bilgisayar / Telefon" seçimini yaptı mı?</summary>
    public static bool PlatformChosen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { PlatformChosen = false; LanguageChanged = null; }

    /// <summary>true: telefon (dokunmatik kontroller), false: bilgisayar (klavye + fare).</summary>
    public static bool TouchMode
    {
        get => PhoneSupport && PlayerPrefs.GetInt(KeyTouch, Application.isMobilePlatform ? 1 : 0) == 1;
        set { PlayerPrefs.SetInt(KeyTouch, value ? 1 : 0); PlayerPrefs.Save(); ApplyQuality(); }
    }

    /// <summary>Telefonda daha az gerçek zamanlı ışık ve gölge (akıcı oynansın diye).</summary>
    public static void ApplyQuality()
    {
        if (TouchMode)
        {
            QualitySettings.pixelLightCount = 3;
            QualitySettings.shadowDistance = 16f;
            QualitySettings.lodBias = 0.6f;
        }
        else
        {
            QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, 6);
            QualitySettings.shadowDistance = 45f;
#if UNITY_WEBGL && !UNITY_EDITOR
            // Tarayıcı daha yavaş: ışık ve gölge biraz daha az
            QualitySettings.pixelLightCount = 4;
            QualitySettings.shadowDistance = 30f;
#endif
        }
    }

    /// <summary>0..1</summary>
    public static float Volume
    {
        get => PlayerPrefs.GetFloat(KeyVolume, 0.8f);
        set { PlayerPrefs.SetFloat(KeyVolume, Mathf.Clamp01(value)); Apply(); }
    }

    /// <summary>0.2..3 (1 = varsayılan)</summary>
    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(KeySensitivity, 1f);
        set { PlayerPrefs.SetFloat(KeySensitivity, Mathf.Clamp(value, 0.2f, 3f)); Apply(); }
    }

    /// <summary>0.5..2 (1 = varsayılan)</summary>
    public static float Brightness
    {
        get => PlayerPrefs.GetFloat(KeyBrightness, 1f);
        set { PlayerPrefs.SetFloat(KeyBrightness, Mathf.Clamp(value, 0.5f, 2f)); Apply(); }
    }

    public static void Save() => PlayerPrefs.Save();

    /// <summary>Ayarları sahneye uygular (ses seviyesi, ışık).</summary>
    public static void Apply()
    {
        AudioListener.volume = Volume;
        var atmo = Atmosphere.Instance;
        if (atmo != null) atmo.ApplyBrightness(Brightness);
    }
}
