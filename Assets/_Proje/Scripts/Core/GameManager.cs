using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Nesneleri oyun içinde oluştururken kullanılan malzemeler.</summary>
[Serializable]
public class PropMaterials
{
    public Material wood, darkWood, cloth, rope, glass, metal, gold, leather, food;
}

/// <summary>
/// Oyuncunun kaynakları (akçe, can, pil, eşyalar) ve köyün ilerlemesi.
/// Kayıt alma ve yükleme de buradan yapılır.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static PropMaterials Materials => Instance != null ? Instance.materials : null;

    /// <summary>
    /// TEST: true iken oyun 99999 akçeyle başlar (kayıt yüklenince de). itch.io'ya yüklemeden önce false yap!
    /// </summary>
    public static readonly bool TestMoney = false;
    const int TestMoneyAmount = 99999;

    [Header("Başlangıç")]
    public int startCoins = 8;
    public int startHealth = 3;
    public int maxHealth = 5;

    [Header("Fener")]
    [Tooltip("Normal fenerin pili kaç saniyede biter.")]
    public float batterySeconds = 200f;
    [Tooltip("Güçlü fenerin pili kaç saniyede biter.")]
    public float strongBatterySeconds = 320f;

    [Header("Zorluk")]
    [Tooltip("Bu kadar onarımdan sonra yeni bir canavar gelir.")]
    public int[] extraMonsterAt = { 3, 6 };
    public float monsterSpeedUpPerUpgrade = 0.12f;
    [Tooltip("Bu kadar onarımdan sonra canavarlar fener ışığından korkmaz olur.")]
    public int lightResistAfter = 2;

    /// <summary>Canavarlar artık fenerden etkilenmiyor mu? (yeterince onarım yapıldı)</summary>
    public bool MonstersLightResistant => CompletedUpgrades >= lightResistAfter;

    [Header("Bağlantılar")]
    public PropMaterials materials = new PropMaterials();
    public Monster monsterTemplate;
    public Transform[] monsterSpawnPoints;
    public Transform respawnPoint;

    public int Coins { get; private set; }
    public int Health { get; private set; }
    public float Battery { get; private set; } = 100f;
    public bool StrongFlashlight { get; private set; }
    public int CompletedUpgrades { get; private set; }
    public int TotalUpgrades => UpgradeStation.All.Count;
    public bool Won => TotalUpgrades > 0 && CompletedUpgrades >= TotalUpgrades;

    readonly Dictionary<ItemType, int> items = new Dictionary<ItemType, int>();
    readonly HashSet<string> collected = new HashSet<string>();
    readonly HashSet<int> letters = new HashSet<int>();

    public int LetterCount => letters.Count;
    public bool HasLetter(int i) => letters.Contains(i);

    /// <summary>Dedenin mektubundan bir sayfa bulundu: defter o sayfada açılır.</summary>
    public void FoundLetter(int i, bool openJournal = true)
    {
        if (i < 0 || !letters.Add(i)) return;
        AudioManager.Play2D("fisilti", 0.4f, 0.7f);
        string msg = Loc.T($"Dedenin mektubundan bir sayfa buldun! ({letters.Count}/{Letters.Count})   [J] defter",
                           $"You found a page of grandfather's letter! ({letters.Count}/{Letters.Count})   [J] journal");
        // Defter açılmayacaksa (ev olayının kendi mesajı varken) üstte küçük bildirim olarak göster
        if (openJournal) GameHUD.Show(msg, 5f);
        else GameHUD.Toast(msg, 7f);
        Notify();
        if (openJournal) GameFlow.Instance.OpenJournal(i);
    }
    int spawnedExtraMonsters;

    public event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        Coins = TestMoney ? TestMoneyAmount : startCoins;
        Health = startHealth;
    }

    void Notify() => Changed?.Invoke();

    // ---------- Kaynaklar ----------

    public void AddCoins(int amount) { Coins += amount; Notify(); }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        Notify();
        return true;
    }

    public void Heal(int amount) { Health = Mathf.Min(maxHealth, Health + amount); Notify(); }

    // ---------- Fener ----------

    public void DrainBattery(float seconds, float multiplier = 1f)
    {
        float total = StrongFlashlight ? strongBatterySeconds : batterySeconds;
        Battery = Mathf.Max(0f, Battery - 100f * seconds * multiplier / total);
    }

    public void RechargeBattery() { Battery = 100f; Notify(); }

    /// <summary>Pili verilen miktar kadar doldurur (en fazla %100).</summary>
    public void AddBattery(float amount) { Battery = Mathf.Min(100f, Battery + amount); Notify(); }

    /// <summary>Pilden bir miktar emilir (ör. cinli evde yanlış yer).</summary>
    public void TakeBattery(float amount) { Battery = Mathf.Max(0f, Battery - amount); Notify(); }

    [Tooltip("Güvenli bölgede (onarılmış yerler, dükkân) pil en fazla yüzde kaça kadar dolar.")]
    public float safeChargeCap = 60f;
    [Tooltip("Güvenli bölgede pil dakikada yüzde kaç dolar.")]
    public float safeChargePerMinute = 20f;

    /// <summary>Güvenli bölgede yavaş şarj. Sınıra ulaşınca durur; tam dolum için pil gerekir.</summary>
    public void ChargeAtSafeSpot(float seconds)
    {
        if (Battery >= safeChargeCap) return;
        Battery = Mathf.Min(safeChargeCap, Battery + safeChargePerMinute * seconds / 60f);
    }

    // ---------- Eşyalar ----------

    public int ItemCount(ItemType t) => items.TryGetValue(t, out var n) ? n : 0;
    public bool HasItem(ItemType t) => ItemCount(t) > 0;

    public void AddItem(ItemType t, int count)
    {
        if (ItemDB.Get(t).permanent)
        {
            if (t == ItemType.ElFeneri) { StrongFlashlight = true; Battery = 100f; }
        }
        else
        {
            items[t] = ItemCount(t) + count;
        }
        // Üç dedektör parçası birleşince dedektör olur
        if (t == ItemType.DedektorParcasi && ItemCount(ItemType.DedektorParcasi) >= DetectorParts && !HasItem(ItemType.Dedektor))
        {
            RemoveItem(ItemType.DedektorParcasi, DetectorParts);
            items[ItemType.Dedektor] = 1;
            AudioManager.Play2D("zil", 0.4f, 1.5f);
            GameHUD.Show(Loc.T("Üç parçayı birleştirdin: dedenin DEDEKTÖRÜ! Görünmeyen şeylerin yakınında tıklar.",
                               "You put the three parts together: grandfather's DETECTOR! It clicks near unseen things."), 5f);
        }
        else if (t == ItemType.DedektorParcasi)
            GameHUD.Toast(Loc.T($"Dedektör parçası {ItemCount(ItemType.DedektorParcasi)}/{DetectorParts}", $"Detector part {ItemCount(ItemType.DedektorParcasi)}/{DetectorParts}"));
        Notify();
    }

    public bool RemoveItem(ItemType t, int count = 1)
    {
        if (ItemCount(t) < count) return false;
        items[t] = ItemCount(t) - count;
        if (items[t] <= 0) items.Remove(t);
        Notify();
        return true;
    }

    /// <summary>Envanterdeki eşyalar, dükkân sırasıyla.</summary>
    public List<ItemType> OwnedItems()
    {
        var list = new List<ItemType>();
        foreach (var t in ItemDB.InventoryOrder) if (HasItem(t)) list.Add(t);
        return list;
    }

    public bool CanBuy(ItemType t)
    {
        var info = ItemDB.Get(t);
        if (SolvedHouses < info.housesRequired) return false;
        if (info.permanent && t == ItemType.ElFeneri && StrongFlashlight) return false;
        if (info.tool && HasItem(t)) return false;
        return Coins >= info.price;
    }

    public bool Buy(ItemType t)
    {
        if (!CanBuy(t)) return false;
        var info = ItemDB.Get(t);
        SpendCoins(info.price);
        AddItem(t, info.packSize);
        return true;
    }

    // ---------- Dünya ----------

    public void MarkCollected(string id) => collected.Add(id);
    public bool IsCollected(string id) => collected.Contains(id);

    // ---------- Evler ----------

    public const int DetectorParts = 3;
    [Tooltip("Her temizlenen evde canavarların kovalama hızı bu kadar artar.")]
    public float monsterSpeedUpPerHouse = 0.06f;

    public int SolvedHouses { get { int n = 0; foreach (var h in HouseEvent.All) if (h.Solved) n++; return n; } }
    public int TotalHouses => HouseEvent.All.Count;

    /// <summary>Bir evin olayı çözüldü: ev temizlendi.</summary>
    public void HouseSolved(HouseEvent house)
    {
        AddCoins(house.coinReward);
        foreach (var m in Monster.All) m.chaseSpeed += monsterSpeedUpPerHouse;
        AudioManager.Play2D("zil", 0.5f, 1.2f);
        // Evin kendi olay mesajı ekranın ortasında kalsın; bu bilgi üstte bildirim olarak görünür
        GameHUD.Toast(Loc.T($"{house.Title} temizlendi: artık aydınlık ve güvenli, fenerin burada şarj olur. +{house.coinReward} akçe",
                            $"{house.Title} is cleansed: lit and safe now, your flashlight charges here. +{house.coinReward} coins"), 7f);
        foreach (var t in ItemDB.ShopOrder)
        {
            var info = ItemDB.Get(t);
            if (info.housesRequired > 0 && info.housesRequired == SolvedHouses)
                GameHUD.Toast(Loc.T($"Dükkânda yeni eşya açıldı: {info.name}", $"New item in the shop: {info.name}"), 7f);
        }
        Notify();
    }

    public void UpgradeCompleted(UpgradeStation station)
    {
        CompletedUpgrades++;
        AddCoins(station.coinReward);
        foreach (var m in Monster.All) m.chaseSpeed += monsterSpeedUpPerUpgrade;

        if (Won)
        {
            // Oyun artık burada bitmiyor: final dedenin konağında
            GameHUD.Show(Loc.T($"{station.DisplayName} onarıldı! Köyün bütün ışıkları yandı... ama borç hâlâ ödenmedi.\nDedenin konağı seni bekliyor.",
                               $"{station.DisplayName} repaired! Every light in the village is burning... but the debt is still unpaid.\nGrandfather's mansion is waiting for you."), 8f);
        }
        else if (CompletedUpgrades == lightResistAfter)
            GameHUD.Show(Loc.T($"{station.DisplayName} onarıldı! +{station.coinReward} akçe.\nCanavarlar ışığa alıştı: fener onları artık durdurmuyor! Tütsü, tuzak ve ışıklı güvenli yerler işe yarar.",
                               $"{station.DisplayName} repaired! +{station.coinReward} coins.\nThe monsters got used to the light: your flashlight no longer stops them! Use incense, traps and lit safe places."), 8f);
        else
            GameHUD.Show(Loc.T($"{station.DisplayName} onarıldı! +{station.coinReward} akçe. Karanlıkta bir şey öfkeyle uludu...", $"{station.DisplayName} repaired! +{station.coinReward} coins. Something howled with rage in the dark..."), 5f);
        AudioManager.PlayAt("hirlama", FarPointFromPlayer(40f), 0.9f, 120f, 0.7f);
        SpawnExtraMonsters();
        GameFlow.Instance.SaveNow();
        Notify();
    }

    void SpawnExtraMonsters()
    {
        int wanted = 0;
        foreach (int at in extraMonsterAt) if (CompletedUpgrades >= at) wanted++;
        while (spawnedExtraMonsters < wanted && monsterTemplate != null)
        {
            var pos = FarPointFromPlayer(55f);
            var m = Instantiate(monsterTemplate, pos, Quaternion.identity);
            m.name = "Canavar (yeni)";
            m.chaseSpeed = monsterTemplate.chaseSpeed;
            spawnedExtraMonsters++;
        }
    }

    Vector3 FarPointFromPlayer(float minDistance)
    {
        var player = GameFlow.Instance != null ? GameFlow.Instance.player : null;
        Vector3 best = Vector3.zero;
        float bestD = -1f;
        if (monsterSpawnPoints != null)
            foreach (var sp in monsterSpawnPoints)
            {
                if (sp == null) continue;
                float d = player ? Vector3.Distance(sp.position, player.transform.position) : 999f;
                if (d > bestD) { bestD = d; best = sp.position; }
                if (d > minDistance && UnityEngine.Random.value < 0.5f) return sp.position;
            }
        return best;
    }

    /// <summary>Canavar yakaladığında akçenin bir kısmı kesesiyle birlikte orada düşer; geri dönüp alabilirsin.</summary>
    void DropCoins(Vector3 around, int amount)
    {
        Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(1.5f, 3f);
        var p = Shapes.OnGround(new Vector3(around.x + dir.x, 0f, around.z + dir.y));
        CoinPouch.Create(p, amount, null);
    }

    /// <summary>Yerinde bir can kaybı (ev olayları): ışınlanma yok, canavar yine gelir.</summary>
    public void Hurt()
    {
        Health--;
        Notify();
        if (Health <= 0) GameFlow.Instance.GameOver();
    }

    /// <summary>Canavar yakaladıktan sonra çağrılır.</summary>
    public void LoseHeart()
    {
        Health--;
        var player = GameFlow.Instance.player;
        int lost = Mathf.CeilToInt(Coins * 0.3f);
        if (lost > 0)
        {
            Coins -= lost;
            DropCoins(player.transform.position, lost);
        }
        Notify();

        if (Health <= 0)
        {
            GameFlow.Instance.GameOver();
            return;
        }

        if (respawnPoint) player.Teleport(respawnPoint.position, respawnPoint.eulerAngles.y);
        GameHUD.Show(lost > 0
            ? Loc.T($"Köy meydanında uyandın. {lost} akçelik kesen yakalandığın yerde düştü. Kalan can: {Health}", $"You woke up in the village square. A pouch with {lost} coins fell where you were caught. Hearts left: {Health}")
            : Loc.T($"Köy meydanında uyandın. Kalan can: {Health}", $"You woke up in the village square. Hearts left: {Health}"), 5f);
        foreach (var m in Monster.All) m.RetreatFar();
    }

    // ---------- Kayıt ----------

    public SaveData BuildSave(string saveName, float playTime)
    {
        var player = GameFlow.Instance.player;
        var d = new SaveData
        {
            name = saveName,
            playTime = playTime,
            coins = Coins,
            health = Health,
            battery = Battery,
            strongFlashlight = StrongFlashlight,
            playerPosition = player.transform.position,
            playerRotationY = player.transform.eulerAngles.y,
            completedUpgrades = CompletedUpgrades,
            totalUpgrades = TotalUpgrades,
        };
        foreach (var kv in items) d.items.Add(new ItemStack { type = kv.Key, count = kv.Value });
        d.letters.AddRange(letters);
        d.collected.AddRange(collected);
        foreach (var p in Pickup.All)
            if (p is CoinPouch c && string.IsNullOrEmpty(c.id))
                d.dropped.Add(new DroppedSupply { position = c.transform.position, amount = c.amount, variant = -1 }); // düşen akçe kesesi
        foreach (var st in UpgradeStation.All) d.stations.Add(st.ToSave());
        foreach (var t in PlacedTrap.All)
            if (!t.sprung) d.traps.Add(new PlacedTrapSave { type = t.type, position = t.transform.position, rotationY = t.transform.eulerAngles.y });
        return d;
    }

    public void ApplySave(SaveData d)
    {
        Coins = TestMoney ? Mathf.Max(d.coins, TestMoneyAmount) : d.coins;
        Health = Mathf.Max(1, d.health);
        Battery = d.battery;
        StrongFlashlight = d.strongFlashlight;
        items.Clear();
        foreach (var it in d.items) items[it.type] = it.count;
        letters.Clear();
        if (d.letters != null) foreach (var l in d.letters) letters.Add(l);

        collected.Clear();
        foreach (var id in d.collected) collected.Add(id);
        foreach (var p in Pickup.All.ToArray())
            if (!string.IsNullOrEmpty(p.id) && collected.Contains(p.id)) Destroy(p.gameObject);
        foreach (var dr in d.dropped)
            if (dr.variant < 0) CoinPouch.Create(dr.position, dr.amount, null); // eski kayıtlardaki erzaklar yok sayılır
        foreach (var c in Container.All)
            if (!string.IsNullOrEmpty(c.id) && collected.Contains(c.id)) c.SetOpened();
        foreach (var door in Door.All)
            if (!string.IsNullOrEmpty(door.id) && collected.Contains(door.id)) door.Unlock(false);
        foreach (var h in HouseEvent.All)
        {
            if (!string.IsNullOrEmpty(h.id) && collected.Contains(h.id)) h.RestoreSolved();
            h.RestoreProgress();
        }

        CompletedUpgrades = 0;
        foreach (var s in d.stations)
        {
            var st = UpgradeStation.All.Find(x => x.id == s.id);
            if (st == null) continue;
            st.FromSave(s);
            if (st.Done) CompletedUpgrades++;
        }
        foreach (var m in Monster.All) m.chaseSpeed += monsterSpeedUpPerUpgrade * CompletedUpgrades + monsterSpeedUpPerHouse * SolvedHouses;

        foreach (var t in d.traps) PlacedTrap.Create(t.type, t.position, t.rotationY);

        GameFlow.Instance.player.Teleport(d.playerPosition, d.playerRotationY);
        SpawnExtraMonsters();
        Notify();
    }
}
