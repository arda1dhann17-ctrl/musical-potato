using UnityEngine;

/// <summary>Ses, fare hassasiyeti ve parlaklık ayarları. PlayerPrefs'te saklanır.</summary>
public static class GameSettings
{
    const string KeyVolume = "ayar_ses";
    const string KeySensitivity = "ayar_hassasiyet";
    const string KeyBrightness = "ayar_parlaklik";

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
