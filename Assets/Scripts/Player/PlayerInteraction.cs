using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private VoidEventSO interact;

    private InteractRadius interactRadius;

    private void Awake()
    {
        interactRadius = GetComponent<InteractRadius>();
    }

    private void OnEnable()
    {
        interact.OnEventRaised += OnInteract;
    }

    private void OnDisable()
    {
        interact.OnEventRaised -= OnInteract;

    }

    private void OnInteract()
    {
        foreach (IInteractable interactable in interactRadius.currentInteractables)
        {
            interactable.Interact(gameObject);
        }
    }


}
