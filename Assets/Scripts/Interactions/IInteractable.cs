using UnityEngine;

public interface IInteractable
{
    public bool Interact(GameObject instigator);
    public void SetInteractableState(bool isActive);
}
