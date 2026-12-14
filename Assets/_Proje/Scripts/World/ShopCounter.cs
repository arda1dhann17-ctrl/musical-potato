using UnityEngine;

/// <summary>Dükkân tezgâhı: etkileşince alışveriş penceresi açılır.</summary>
public class ShopCounter : MonoBehaviour, IInteractable
{
    public string shopkeeperName = "Yaşlı Hüsnü";

    public string DisplayKeeper => Loc.T(shopkeeperName, "Old Hüsnü");
    public string Prompt => Loc.T($"[E] {shopkeeperName}'nün dükkânı", "[E] Old Hüsnü's shop");

    public void Interact(PlayerController player)
    {
        GameFlow.Instance.OpenShop(this);
    }
}
