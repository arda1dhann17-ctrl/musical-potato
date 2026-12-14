/// <summary>Oyuncunun bakıp [E] ile etkileşebildiği her şey.</summary>
public interface IInteractable
{
    /// <summary>Ekranın altında gösterilen yazı. Boşsa hiçbir şey gösterilmez.</summary>
    string Prompt { get; }

    void Interact(PlayerController player);
}
