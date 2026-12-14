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
    PilKucuk,       // Feneri yarıya kadar doldurur (kayıtlar bozulmasın diye yeni eşyalar hep en sonda)
    Kibrit,         // Mum yakmak için
    Mum,            // Yere koyulur: kısa süre küçük güvenli ışık
    Tahta,          // Ahşap onarımlar
    GazYagi,        // Fener direkleri ve değirmen
    Yiyecek,        // Ye: nefes dolar; dükkâna satılabilir
    Anahtar,        // Kilitli sandık açar
    Maymuncuk,      // Kilitli sandığı gürültüyle açar
    DedektorParcasi,// Üç tanesi birleşince dedektör olur
    Dedektor,       // Cinli evde görünmeyeni bulur (tükenmez)
}

public class ItemInfo
{
    public ItemType type;
    public string nameTr, nameEn;
    public string descriptionTr, descriptionEn;
    public string iconTr, iconEn;
    public string name => Loc.T(nameTr, nameEn ?? nameTr);
    public string description => Loc.T(descriptionTr, descriptionEn ?? descriptionTr);
    public int price;
    public int packSize = 1;       // Bir satın alımda kaç adet gelir
    public bool usable;            // Q ile kullanılabilir mi
    public bool permanent;         // Envantere girmez, kalıcı yükseltme
    public bool tool;              // Kullanınca tükenmez
    public int housesRequired;     // Dükkânda açılması için kaç ev temizlenmeli (0: baştan açık)
    public Color color;            // Arayüzdeki simge rengi
    public string icon => Loc.T(iconTr, iconEn ?? iconTr); // Arayüzde gösterilen kısa simge
}

public static class ItemDB
{
    static readonly Dictionary<ItemType, ItemInfo> items = new Dictionary<ItemType, ItemInfo>();

    /// <summary>Dükkânda satılanlar (yiyecek ve anahtar satılmaz, sadece bulunur).</summary>
    public static readonly ItemType[] ShopOrder =
    {
        ItemType.PilKucuk, ItemType.Pil, ItemType.Kibrit, ItemType.Mum, ItemType.Tutsu, ItemType.IlkYardim,
        ItemType.Tuzak, ItemType.TuzakIp, ItemType.Maymuncuk,
        ItemType.Tahta, ItemType.Civi, ItemType.Halat, ItemType.GazYagi, ItemType.TamirCantasi,
        ItemType.Cekic, ItemType.ElFeneri,
    };

    /// <summary>Eşya çubuğundaki sıra: önce kullanılanlar, sonra malzemeler.</summary>
    public static readonly ItemType[] InventoryOrder =
    {
        ItemType.PilKucuk, ItemType.Pil, ItemType.Mum, ItemType.Tutsu, ItemType.IlkYardim, ItemType.Yiyecek,
        ItemType.Tuzak, ItemType.TuzakIp, ItemType.Kibrit, ItemType.Anahtar, ItemType.Maymuncuk,
        ItemType.Tahta, ItemType.Civi, ItemType.Halat, ItemType.GazYagi, ItemType.TamirCantasi, ItemType.Cekic,
        ItemType.Dedektor, ItemType.DedektorParcasi,
    };

    static ItemDB()
    {
        Add(ItemType.Tuzak, "TUZAK", "Demir ayı kapanı. Yere kur (Q); üstüne basan canavarı yaralayıp kaçırır. Tek kullanımlık.",
            25, usable: true, color: new Color(0.55f, 0.55f, 0.6f), icon: "TZ");
        Add(ItemType.TuzakIp, "TUZAK İP", "Çanlı alarm ipi. Yola ger (Q); canavar geçerse zil çalar ve yönünü öğrenirsin.",
            12, usable: true, color: new Color(0.75f, 0.6f, 0.35f), icon: "İP");
        Add(ItemType.ElFeneri, "EL FENERİ", "Daha uzağa ve geniş aydınlatan güçlü fener. Pili de daha yavaş biter.",
            60, permanent: true, color: new Color(1f, 0.9f, 0.5f), icon: "FN");
        Add(ItemType.PilKucuk, "KÜÇÜK PİL", "Fenerinin pilini yarısı kadar doldurur (Q).",
            5, usable: true, color: new Color(0.35f, 0.65f, 0.35f), icon: "pl");
        Add(ItemType.Pil, "BÜYÜK PİL", "Fenerini tamamen doldurur (Q).",
            15, usable: true, color: new Color(0.4f, 0.8f, 0.4f), icon: "PL");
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

        Add(ItemType.Kibrit, "KİBRİT", "Mum yakmak için gerekir. 3'lü kutu.",
            3, packSize: 3, color: new Color(0.9f, 0.45f, 0.2f), icon: "KB");
        Add(ItemType.Mum, "MUM", "Yere koy ve yak (Q, 1 kibrit harcar): bir buçuk dakika küçük bir güvenli ışık verir.",
            5, usable: true, color: new Color(1f, 0.92f, 0.7f), icon: "MM");
        Add(ItemType.Tahta, "TAHTA", "Ev, kuyu, çan ve değirmen onarımlarında harcanır. 2'li.",
            8, packSize: 2, color: new Color(0.7f, 0.5f, 0.3f), icon: "TH");
        Add(ItemType.GazYagi, "GAZ YAĞI", "Fener direklerini ve değirmeni çalıştırmak için harcanır.",
            10, color: new Color(0.5f, 0.6f, 0.75f), icon: "GY");
        Add(ItemType.Yiyecek, "YİYECEK", "Ye (Q): nefesin dolar ve yarım dakika daha az yorulursun. Dükkâna da satılabilir.",
            0, usable: true, color: new Color(0.85f, 0.7f, 0.35f), icon: "YY");
        Add(ItemType.Anahtar, "ANAHTAR", "Kilitli bir sandığı sessizce açar. Tek kullanımlık.",
            0, color: new Color(0.85f, 0.75f, 0.35f), icon: "AN");
        Add(ItemType.Maymuncuk, "MAYMUNCUK", "Kilitli bir sandığı zorla açar ama çok ses çıkarır. Tek kullanımlık.",
            12, color: new Color(0.6f, 0.6f, 0.65f), icon: "MY");
        Add(ItemType.DedektorParcasi, "DEDEKTÖR PARÇASI", "Dedenin yaptığı garip aletin bir parçası. Üç parça birleşince dedektör olur.",
            0, color: new Color(0.55f, 0.75f, 0.8f), icon: "DP");
        Add(ItemType.Dedektor, "DEDEKTÖR", "Dedenin aleti. Görünmeyen şeylerin yakınında tıklar; yaklaştıkça hızlanır. Tükenmez.",
            0, tool: true, color: new Color(0.45f, 0.9f, 0.95f), icon: "DT");

        // English
        Unlocks();
        En(ItemType.DedektorParcasi, "DETECTOR PART", "DP", "A part of grandfather's strange device. Three parts make a detector.");
        En(ItemType.Dedektor, "DETECTOR", "DT", "Grandfather's device. It clicks near unseen things, faster as you get closer. Never wears out.");
        En(ItemType.Tuzak, "TRAP", "TP", "Iron bear trap. Place it on the ground (Q); it wounds the monster that steps on it and drives it away. Single use.");
        En(ItemType.TuzakIp, "TRIP WIRE", "TW", "Alarm rope with bells. Stretch it across a path (Q); if the monster crosses it, the bell rings and you learn where it is.");
        En(ItemType.ElFeneri, "FLASHLIGHT", "FL", "A stronger flashlight that lights farther and wider. Its battery also lasts longer.");
        En(ItemType.Kibrit, "MATCHES", "MT", "Needed to light candles. Box of 3.");
        En(ItemType.Mum, "CANDLE", "CN", "Place and light it (Q, uses 1 match): gives a small safe light for a minute and a half.");
        En(ItemType.Tahta, "PLANKS", "PK", "Used up repairing houses, the well, the bell and the windmill. Pack of 2.");
        En(ItemType.GazYagi, "LAMP OIL", "OL", "Used up to run the lamp posts and the windmill.");
        En(ItemType.Yiyecek, "FOOD", "FD", "Eat it (Q): your breath recovers and you tire less for half a minute. Can also be sold at the shop.");
        En(ItemType.Anahtar, "KEY", "KY", "Quietly opens a locked chest. Single use.");
        En(ItemType.Maymuncuk, "LOCKPICK", "LP", "Forces a locked chest open, but makes a lot of noise. Single use.");
        En(ItemType.PilKucuk, "SMALL BATTERY", "bt", "Recharges your flashlight by half (Q).");
        En(ItemType.Pil, "LARGE BATTERY", "BT", "Fully recharges your flashlight (Q).");
        En(ItemType.TamirCantasi, "REPAIR KIT", "RK", "Used up in mechanical repairs such as lamp posts and the windmill.");
        En(ItemType.Civi, "NAILS", "NL", "Used up in wooden repairs. Pack of 5.");
        En(ItemType.Cekic, "HAMMER", "HM", "Needed for wooden repairs. Never wears out.");
        En(ItemType.Halat, "ROPE", "RP", "Used up repairing the well and the chapel bell.");
        En(ItemType.Tutsu, "INCENSE", "IN", "Burn it (Q): nearby monsters flee from the smoke.");
        En(ItemType.IlkYardim, "FIRST AID", "FA", "Use it (Q): restore 1 heart.");
    }

    static void En(ItemType type, string name, string icon, string desc)
    {
        var i = items[type];
        i.nameEn = name;
        i.iconEn = icon;
        i.descriptionEn = desc;
    }

    static void Add(ItemType type, string name, string desc, int price, int packSize = 1, bool usable = false,
                    bool permanent = false, bool tool = false, Color color = default, string icon = "?")
    {
        items[type] = new ItemInfo
        {
            type = type, nameTr = name, descriptionTr = desc, price = price, packSize = packSize,
            usable = usable, permanent = permanent, tool = tool, color = color, iconTr = icon,
        };
    }

    public static ItemInfo Get(ItemType type) => items[type];

    /// <summary>Dükkânda evler temizlendikçe açılan eşyalar.</summary>
    static void Unlocks()
    {
        items[ItemType.Tuzak].housesRequired = 1;
        items[ItemType.ElFeneri].housesRequired = 2;
    }
}
