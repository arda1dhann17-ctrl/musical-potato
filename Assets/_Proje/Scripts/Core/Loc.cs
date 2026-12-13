/// <summary>
/// Dil desteği (Türkçe / English). Kullanım: Loc.T("Türkçe metin", "English text").
/// Dil, Ayarlar'dan veya ana menüdeki dil düğmesinden değiştirilir.
/// </summary>
public static class Loc
{
    public static bool En => GameSettings.Language == 1;
    public static string T(string tr, string en) => En ? en : tr;
}
