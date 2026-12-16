using UnityEngine;

/// <summary>Olay noktalarının sahibi (ev olayları, konaktaki final).</summary>
public interface ISpotOwner
{
    string SpotPrompt(EventSpot spot);
    void SpotUsed(EventSpot spot, PlayerController player);
}

/// <summary>
/// Bir ev olayının etkileşilen noktası: ayna, radyo, duvar çizimleri, ambar kapağı, saman yığını...
/// Ne olacağına sahibi olan ev (HouseEvent) karar verir.
/// </summary>
public class EventSpot : MonoBehaviour, IInteractable
{
    [Tooltip("ISpotOwner olan bileşen (HouseEvent ya da MansionFinal).")]
    public MonoBehaviour owner;
    [Tooltip("Ev içinde bu noktayı ayırt eden kısa ad.")]
    public string key;
    public string labelTr, labelEn;

    public string Label => Loc.T(labelTr, labelEn);
    public string Prompt => owner is ISpotOwner o ? o.SpotPrompt(this) : "";

    public void Interact(PlayerController player)
    {
        if (owner is ISpotOwner o) o.SpotUsed(this, player);
    }
}
