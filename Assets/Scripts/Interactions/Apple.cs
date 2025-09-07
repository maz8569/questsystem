using UnityEngine;

public class Apple : Collectable
{
    [SerializeField] private StringEventSO startQuest;
    [SerializeField] private QuestInfoSO appleCollectQuest;

    protected override void OnPickUp()
    {
        startQuest.RaiseEvent(appleCollectQuest.id);
    }
}
