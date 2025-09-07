using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private CollectableType item;
    [SerializeField] private InventoryEventSO collectItem;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnPickUp();
            collectItem.RaiseEvent(item);
            Destroy(gameObject);
        }    
    }

    protected virtual void OnPickUp()
    {
    }

}
