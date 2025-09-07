using TMPro;
using UnityEngine;

public class CoinsUI : MonoBehaviour
{
    [SerializeField] private InventoryEventSO inventoryUpdated;
    [SerializeField] private TextMeshProUGUI coinsText;

    private void OnEnable()
    {
        inventoryUpdated.OnEventRaised += OnInventoryUpdated;
    }

    private void OnDisable()
    {  
        inventoryUpdated.OnEventRaised += OnInventoryUpdated;
    }

    private void OnInventoryUpdated((CollectableType type, int count) param)
    {
        if(param.type == CollectableType.Coin)
        {
            coinsText.text = param.count.ToString();
        }
    }
}
