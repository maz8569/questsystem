using UnityEngine;

public abstract class InteractBase : MonoBehaviour, IInteractable
{
    [SerializeField] private Material regular;
    [SerializeField] private Material highlited;
    [SerializeField] private SpriteRenderer sprite;

    public abstract bool Interact(GameObject instigator);

    public void SetInteractableState(bool isActive)
    {
        sprite.material = isActive ? highlited : regular;
    }
}
