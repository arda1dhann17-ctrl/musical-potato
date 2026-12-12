using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Erzak sayısını ve köyün gelişimini tutar.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("Yere düşen erzaklar için kullanılan malzeme.")]
    public Material supplyMaterial;

    [Tooltip("Her geliştirme tamamlandığında hayaletlerin kovalama hızına eklenir.")]
    public float ghostSpeedUpPerUpgrade = 0.3f;

    public int Supplies { get; private set; }
    public int CompletedUpgrades { get; private set; }
    public int TotalUpgrades => UpgradeStation.All.Count;
    public bool Won => TotalUpgrades > 0 && CompletedUpgrades >= TotalUpgrades;

    public event Action Changed;

    void Awake()
    {
        Instance = this;
    }

    public void AddSupplies(int amount)
    {
        Supplies += amount;
        Changed?.Invoke();
    }

    /// <summary>En fazla <paramref name="amount"/> kadar erzak alır, gerçekte alınanı döndürür.</summary>
    public int TakeSupplies(int amount)
    {
        int taken = Mathf.Min(amount, Supplies);
        Supplies -= taken;
        if (taken > 0) Changed?.Invoke();
        return taken;
    }

    public void UpgradeCompleted(UpgradeStation station)
    {
        CompletedUpgrades++;
        foreach (var ghost in Ghost.All) ghost.chaseSpeed += ghostSpeedUpPerUpgrade;

        if (Won)
            GameHUD.Show("Köy ayağa kalktı! Şimdilik bu kadar, yorumlarını bekliyoruz.", 8f);
        else
            GameHUD.Show($"{station.displayName} tamamlandı. Hayaletler huzursuzlanıyor...", 4f);

        Changed?.Invoke();
    }

    /// <summary>Hayalet erzak düşürttüğünde etrafa saçar.</summary>
    public void ScatterSupplies(Vector3 around, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(4f, 8f);
            Supply.Create(new Vector3(around.x + dir.x, 0f, around.z + dir.y), 1, supplyMaterial);
        }
    }
}
