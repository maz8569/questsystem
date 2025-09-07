using UnityEngine;

public class Conversant : InteractBase
{
    [Header("Events")]
    [SerializeField] private StringEventSO startQuest;
    [SerializeField] private StringEventSO endQuest;
    [SerializeField] private QuestEventSO questStateChanged;

    [Header("Conversant config")]
    [SerializeField] private QuestInfoSO questinfo;
    [SerializeField] private bool startQuestPoint;
    [SerializeField] private bool endQuestPoint;
    [SerializeField] private QuestIcon questIcon;

    private QuestState currentQuestState;

    private void OnEnable()
    {
        questStateChanged.OnEventRaised += OnQuestStateChanged;
    }

    private void OnDisable()
    {
        questStateChanged.OnEventRaised -= OnQuestStateChanged;
    }

    private void OnQuestStateChanged(Quest quest)
    {
        if(quest.info.id.Equals(questinfo.id))
        {
            currentQuestState = quest.state;
            questIcon.SetState(currentQuestState, startQuestPoint, endQuestPoint);
        }
    }

    public override bool Interact(GameObject instigator)
    {
        if(currentQuestState == QuestState.CAN_START && startQuestPoint)
        {
            startQuest.RaiseEvent(questinfo.name);
        }
        else if(currentQuestState == QuestState.CAN_FINISH && endQuestPoint)
        {
            endQuest.RaiseEvent(questinfo.name);
        }
        return true;
    }
}
