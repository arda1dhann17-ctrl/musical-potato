using System.Collections.Generic;
using UnityEngine;

/// <summary>Dükkân tezgâhı: etkileşince alışveriş penceresi açılır.</summary>
public class ShopCounter : MonoBehaviour, IInteractable
{
    public static readonly List<ShopCounter> All = new List<ShopCounter>();

    public string shopkeeperName = "Yaşlı Hüsnü";
    [Tooltip("Dükkânın içi aydınlık: bu mesafede fener yavaşça şarj olur.")]
    public float chargeRadius = 6f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    /// <summary>Bu nokta bir dükkânın yakınında mı?</summary>
    public static bool Near(Vector3 p)
    {
        foreach (var c in All)
            if (Vector3.Distance(p, c.transform.position) < c.chargeRadius) return true;
        return false;
    }

    public string DisplayKeeper => Loc.T(shopkeeperName, "Old Hüsnü");
    public string Prompt => Loc.T($"[E] {shopkeeperName}'nün dükkânı", "[E] Old Hüsnü's shop");

    public void Interact(PlayerController player)
    {
        GameFlow.Instance.OpenShop(this);
    }
}
