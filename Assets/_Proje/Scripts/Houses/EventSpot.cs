using UnityEngine;

/// <summary>
/// Bir ev olayının etkileşilen noktası: ayna, radyo, duvar çizimleri, ambar kapağı, saman yığını...
/// Ne olacağına sahibi olan ev (HouseEvent) karar verir.
/// </summary>
public class EventSpot : MonoBehaviour, IInteractable
{
    public HouseEvent owner;
    [Tooltip("Ev içinde bu noktayı ayırt eden kısa ad.")]
    public string key;
    public string labelTr, labelEn;

    public string Label => Loc.T(labelTr, labelEn);
    public string Prompt => owner != null ? owner.SpotPrompt(this) : "";

    public void Interact(PlayerController player)
    {
        if (owner != null) owner.SpotUsed(this, player);
    }
}
