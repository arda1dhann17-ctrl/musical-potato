using System.Collections.Generic;
using UnityEngine;

/// <summary>Oyundaki tüm eşya türleri. Yeni eşya eklemek için buraya ve
/// <see cref="ItemDB"/> listesine bir satır eklemek yeterli.</summary>
public enum ItemType
{
    Tuzak,          // Ayı kapanı: canavarı bir süre yerinde tutar
    TuzakIp,        // Alarm ipi: canavar geçince zil çalar
    ElFeneri,       // Güçlü el feneri (kalıcı yükseltme)
    Pil,            // Feneri doldurur
    TamirCantasi,   // Fener direği, değirmen gibi mekanik onarımlar
    Civi,           // Ahşap onarımlar
    Cekic,          // Ahşap onarımlar için gerekli alet (tükenmez)
    Halat,          // Kuyu ve çan için
    Tutsu,          // Yakındaki canavarları kaçırır
    IlkYardim,      // 1 can verir
}

public class ItemInfo
{
    public ItemType type;
    public string name;
    public string description;
    public int price;
    public int packSize = 1;       // Bir satın alımda kaç adet gelir
    public bool usable;            // Q ile kullanılabilir mi
    public bool permanent;         // Envantere girmez, kalıcı yükseltme
    public bool tool;              // Kullanınca tükenmez
    public Color color;            // Arayüzdeki simge rengi
    public string icon;            // Arayüzde gösterilen kısa simge
}

public static class ItemDB
{
    static readonly Dictionary<ItemType, ItemInfo> items = new Dictionary<ItemType, ItemInfo>();

    public static readonly ItemType[] ShopOrder =
    {
        ItemType.Tuzak, ItemType.TuzakIp, ItemType.ElFeneri, ItemType.Pil,
        ItemType.TamirCantasi, ItemType.Civi, ItemType.Cekic, ItemType.Halat,
        ItemType.Tutsu, ItemType.IlkYardim,
    };

    static ItemDB()
    {
        Add(ItemType.Tuzak, "TUZAK", "Demir ayı kapanı. Yere kur (Q); üstüne basan canavar 8 saniye kımıldayamaz.",
            25, usable: true, color: new Color(0.55f, 0.55f, 0.6f), icon: "TZ");
        Add(ItemType.TuzakIp, "TUZAK İP", "Çanlı alarm ipi. Yola ger (Q); canavar geçerse zil çalar ve yönünü öğrenirsin.",
            12, usable: true, color: new Color(0.75f, 0.6f, 0.35f), icon: "İP");
        Add(ItemType.ElFeneri, "EL FENERİ", "Daha uzağa ve geniş aydınlatan güçlü fener. Pili de daha yavaş biter.",
            60, permanent: true, color: new Color(1f, 0.9f, 0.5f), icon: "FN");
        Add(ItemType.Pil, "PİL", "Fenerini tamamen doldurur (Q).",
            10, usable: true, color: new Color(0.4f, 0.8f, 0.4f), icon: "PL");
        Add(ItemType.TamirCantasi, "TAMİR ÇANTASI", "Fener direği ve değirmen gibi mekanik onarımlarda harcanır.",
            18, color: new Color(0.8f, 0.3f, 0.25f), icon: "TÇ");
        Add(ItemType.Civi, "ÇİVİ", "Ahşap onarımlarda harcanır. 5'li paket.",
            9, packSize: 5, color: new Color(0.7f, 0.7f, 0.75f), icon: "ÇV");
        Add(ItemType.Cekic, "ÇEKİÇ", "Ahşap onarımlar için gerekli. Tükenmez.",
            30, tool: true, color: new Color(0.6f, 0.45f, 0.3f), icon: "ÇK");
        Add(ItemType.Halat, "HALAT", "Kuyu ve kilise çanı onarımında harcanır.",
            14, color: new Color(0.8f, 0.7f, 0.45f), icon: "HL");
        Add(ItemType.Tutsu, "TÜTSÜ", "Yak (Q): yakındaki canavarlar dumandan kaçar.",
            18, usable: true, color: new Color(0.7f, 0.6f, 0.9f), icon: "TÜ");
        Add(ItemType.IlkYardim, "İLK YARDIM", "Kullan (Q): 1 can kazanırsın.",
            22, usable: true, color: new Color(0.95f, 0.95f, 0.95f), icon: "İY");
    }

    static void Add(ItemType type, string name, string desc, int price, int packSize = 1, bool usable = false,
                    bool permanent = false, bool tool = false, Color color = default, string icon = "?")
    {
        items[type] = new ItemInfo
        {
            type = type, name = name, description = desc, price = price, packSize = packSize,
            usable = usable, permanent = permanent, tool = tool, color = color, icon = icon,
        };
    }

    public static ItemInfo Get(ItemType type) => items[type];
}
