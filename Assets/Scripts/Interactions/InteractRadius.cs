using System.Collections.Generic;
using UnityEngine;

public class InteractRadius : MonoBehaviour
{
    public List<IInteractable> currentInteractables = new();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IInteractable interactable))
        {
            interactable.SetInteractableState(true);
            currentInteractables.Add(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            interactable.SetInteractableState(false);
            currentInteractables.Remove(interactable);
        }
    }
}
