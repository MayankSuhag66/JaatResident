namespace SmartHouse
{
    // Anything the player can aim at and use (desktop E key today; a VR/AR trigger can call the same methods).
    public interface IInteractable
    {
        string Prompt { get; }
        // Performs the action; returns a short feedback message, or null for none.
        string Interact();
    }
}
