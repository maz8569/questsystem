using System.Collections.Generic;
using UnityEngine;

public class BasicInventory : MonoBehaviour
{
    private readonly Dictionary<CollectableType, int> inventory = new();

    [SerializeField] private InventoryEventSO collectItem;
    [SerializeField] private InventoryEventSO inventoryUpdated;

    private void OnEnable()
    {
        collectItem.OnEventRaised += OnCollectItem;
    }

    private void OnDisable()
    {
        collectItem.OnEventRaised -= OnCollectItem;
    }

    private void OnCollectItem((CollectableType type, int count) param)
    {
        if (inventory.ContainsKey(param.type))
        {
            inventory[param.type]+= param.count;
        }
        else
        {
            inventory.Add(param.type, param.count);
        }

        inventoryUpdated.RaiseEvent(param.type, inventory[param.type]);
    }
}
