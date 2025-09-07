using UnityEngine;

public enum CollectableType
{
    None,
    Apple,
    Cat,
    Coin
}
[CreateAssetMenu(fileName = "InventoryEventSO", menuName = "Events/InventoryEventSO")]
public class InventoryEventSO : BaseEventSO<(CollectableType, int)> {

    public void RaiseEvent(CollectableType type, int count = 1)
    {
        RaiseEvent((type, count));
    }

}
