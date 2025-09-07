using UnityEngine;

public class CollectsItemsQuestStep : QuestStep
{
    [SerializeField] private InventoryEventSO inventoryUpdated;
    [SerializeField] private int itemsToCollect = 3;
    [SerializeField] private CollectableType type = CollectableType.Apple;
    private int itemsCollected = 0;

    protected override void SetQuestStepState(string state)
    {
        UpdateState();
    }

    private void Start()
    {
        UpdateState();
    }

    private void OnEnable()
    {
        inventoryUpdated.OnEventRaised += OnInventoryUpdated;
    }

    private void OnDisable()
    {
        inventoryUpdated.OnEventRaised -= OnInventoryUpdated;
    }

    private void OnInventoryUpdated((CollectableType type, int count) param)
    {
        if(type == param.type)
        {
            itemsCollected = param.count;

            UpdateState();

            if (itemsCollected == itemsToCollect) FinishQuestStep();
        }
    }

    private void UpdateState()
    {
        ChangeState("", $"Collected {itemsCollected}/{itemsToCollect} {type}s");
    }

}
