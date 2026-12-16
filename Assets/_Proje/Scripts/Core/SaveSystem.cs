using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemType type;
    public int count;
}

[Serializable]
public class StationSave
{
    public string id;
    public int deposited;
    public List<ItemType> itemsGiven = new List<ItemType>();
    public bool done;
}

[Serializable]
public class DroppedSupply
{
    public Vector3 position;
    public int amount;
    public int variant;
}

[Serializable]
public class PlacedTrapSave
{
    public ItemType type;
    public Vector3 position;
    public float rotationY;
}

/// <summary>Bir kayıt dosyasının tüm içeriği.</summary>
[Serializable]
public class SaveData
{
    public string name;
    public string savedAt;
    public float playTime;

    public int supplies;   // eski sürüm (erzak kaldırıldı), sadece eski kayıtlar okunabilsin diye duruyor
    public int coins;
    public int health;
    public float battery;
    public bool strongFlashlight;
    public List<ItemStack> items = new List<ItemStack>();
    public List<int> letters = new List<int>();             // Bulunan mektup sayfaları

    public Vector3 playerPosition;
    public float playerRotationY;

    public List<string> collected = new List<string>();      // Toplanmış sahne nesneleri (id)
    public List<DroppedSupply> dropped = new List<DroppedSupply>();
    public List<StationSave> stations = new List<StationSave>();
    public List<PlacedTrapSave> traps = new List<PlacedTrapSave>();

    public int completedUpgrades;
    public int totalUpgrades;
}

[Serializable]
class SaveIndex
{
    public List<string> names = new List<string>();
}

/// <summary>
/// Kayıtları PlayerPrefs içinde JSON olarak saklar. Bu yöntem hem bilgisayarda
/// hem de tarayıcı (WebGL) sürümünde çalışır.
/// </summary>
public static class SaveSystem
{
    const string IndexKey = "kayit_liste";
    const string Prefix = "kayit_";

    public static List<string> ListNames()
    {
        var json = PlayerPrefs.GetString(IndexKey, "");
        if (string.IsNullOrEmpty(json)) return new List<string>();
        var index = JsonUtility.FromJson<SaveIndex>(json);
        return index?.names ?? new List<string>();
    }

    public static List<SaveData> ListAll()
    {
        var list = new List<SaveData>();
        foreach (var n in ListNames())
        {
            var d = Load(n);
            if (d != null) list.Add(d);
        }
        list.Sort((a, b) => string.CompareOrdinal(b.savedAt, a.savedAt)); // en yeni üstte
        return list;
    }

    public static bool Exists(string name) => PlayerPrefs.HasKey(Prefix + name);

    public static SaveData Load(string name)
    {
        var json = PlayerPrefs.GetString(Prefix + name, "");
        if (string.IsNullOrEmpty(json)) return null;
        try { return JsonUtility.FromJson<SaveData>(json); }
        catch (Exception e) { Debug.LogWarning("Kayıt okunamadı: " + name + " " + e.Message); return null; }
    }

    public static void Write(SaveData data)
    {
        data.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        PlayerPrefs.SetString(Prefix + data.name, JsonUtility.ToJson(data));
        var names = ListNames();
        if (!names.Contains(data.name)) names.Add(data.name);
        PlayerPrefs.SetString(IndexKey, JsonUtility.ToJson(new SaveIndex { names = names }));
        PlayerPrefs.Save();
    }

    public static void Delete(string name)
    {
        PlayerPrefs.DeleteKey(Prefix + name);
        var names = ListNames();
        names.Remove(name);
        PlayerPrefs.SetString(IndexKey, JsonUtility.ToJson(new SaveIndex { names = names }));
        PlayerPrefs.Save();
    }
}
