namespace RpgEngine.Core;

/// <summary>
/// Implemented by anything the player can interact with: NPCs, doors, chests, signs.
/// </summary>
public interface IInteractable
{
    /// <summary>Triggered when the initiating character interacts with this object.</summary>
    void Interact(Entities.Character initiator);
}
