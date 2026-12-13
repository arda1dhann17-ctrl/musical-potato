using UnityEngine;

/// <summary>Tabela/ilan yazısı: seçili dile göre Türkçe veya İngilizce dokuyu gösterir.</summary>
public class LocalizedSign : MonoBehaviour
{
    public Material turkish;
    public Material english;

    void OnEnable()
    {
        GameSettings.LanguageChanged += Apply;
        Apply();
    }

    void OnDisable() => GameSettings.LanguageChanged -= Apply;

    void Apply()
    {
        var r = GetComponent<Renderer>();
        var m = Loc.En && english != null ? english : turkish;
        if (r != null && m != null) r.sharedMaterial = m;
    }
}
