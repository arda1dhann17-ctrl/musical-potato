using System;
using UnityEngine;

/// <summary>
/// Dedenin mektup sayfaları. Metinler Resources/Hikaye/mektuplar.txt (ve _en) dosyasında,
/// sayfalar tek başına "---" yazan satırlarla ayrılır. Metni değiştirmek için o dosyayı düzenle.
/// </summary>
public static class Letters
{
    public const int Count = 7;

    /// <summary>Her sayfanın saklandığı ev (defterde ipucu olarak gösterilir).</summary>
    static readonly string[] WhereTr = { "Fısıltılı ev", "Kilitli ev", "Cinli ev", "Ayşe'nin evi", "Mehmet'in evi", "Elif'in evi", "Muhtarın evi" };
    static readonly string[] WhereEn = { "The whispering house", "The locked house", "The haunted house", "Ayşe's house", "Mehmet's house", "Elif's house", "The headman's house" };

    static string[] tr, en;

    public static string Where(int i) => Loc.T(WhereTr[i], WhereEn[i]);

    public static string Text(int i)
    {
        var pages = Loc.En ? (en ??= Load("Hikaye/mektuplar_en")) : (tr ??= Load("Hikaye/mektuplar"));
        if (pages == null || pages.Length == 0) pages = tr ??= Load("Hikaye/mektuplar");
        return pages != null && i < pages.Length ? pages[i].Trim() : "...";
    }

    static string[] Load(string path)
    {
        var asset = Resources.Load<TextAsset>(path);
        if (asset == null) return null;
        return asset.text.Replace("\r", "").Split(new[] { "\n---\n" }, StringSplitOptions.RemoveEmptyEntries);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { tr = null; en = null; }
}
