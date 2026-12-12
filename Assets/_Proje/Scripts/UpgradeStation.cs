using System.Collections.Generic;
using UnityEngine;

/// <summary>Erzak bırakılarak geliştirilen köy noktası (kuyu, fener, ev...).</summary>
public class UpgradeStation : MonoBehaviour, IInteractable
{
    public static readonly List<UpgradeStation> All = new List<UpgradeStation>();

    public string displayName = "Ev";
    public int required = 5;
    [Tooltip("Geliştirmeden önce görünen hâli.")]
    public GameObject brokenVisual;
    [Tooltip("Geliştirildikten sonra görünen hâli.")]
    public GameObject fixedVisual;

    int deposited;

    public bool Done => deposited >= required;

    public string Prompt => Done
        ? $"{displayName} (tamamlandı)"
        : $"[E] {displayName}: erzak bırak ({deposited}/{required})";

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    void Start()
    {
        if (brokenVisual) brokenVisual.SetActive(true);
        if (fixedVisual) fixedVisual.SetActive(false);
    }

    public void Interact(PlayerController player)
    {
        if (Done) return;

        int got = GameManager.Instance.TakeSupplies(required - deposited);
        if (got == 0)
        {
            GameHUD.Show("Hiç erzağın yok. Köyde dolaşıp topla.", 2.5f);
            return;
        }

        deposited += got;
        if (!Done)
        {
            GameHUD.Show($"{displayName}: {required - deposited} erzak daha lazım.", 2.5f);
            return;
        }

        if (brokenVisual) brokenVisual.SetActive(false);
        if (fixedVisual) fixedVisual.SetActive(true);
        GameManager.Instance.UpgradeCompleted(this);
    }
}
