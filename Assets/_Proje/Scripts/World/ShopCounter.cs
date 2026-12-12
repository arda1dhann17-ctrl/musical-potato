using UnityEngine;

/// <summary>Dükkân tezgâhı: etkileşince alışveriş penceresi açılır.</summary>
public class ShopCounter : MonoBehaviour, IInteractable
{
    public string shopkeeperName = "Yaşlı Hüsnü";

    public string Prompt => $"[E] {shopkeeperName}'nün dükkânı";

    public void Interact(PlayerController player)
    {
        GameFlow.Instance.OpenShop(this);
    }
}
