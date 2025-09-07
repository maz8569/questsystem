using UnityEngine;

public class QuestStepStateChangedArgs
{
    public QuestStepState state;
    public int stepIndex;
    public string questId;

    public QuestStepStateChangedArgs (QuestStepState state, int stepIndex, string questId)
    {
        this.state = state;
        this.stepIndex = stepIndex;
        this.questId = questId;
    }
}

[CreateAssetMenu(fileName = "QuestStepStateChangedSO", menuName = "Events/QuestStepStateChangedSO")]
public class QuestStepStateChangedSO : BaseEventSO<QuestStepStateChangedArgs>
{
    public void RaiseEvent(string questId, int stepIndex, QuestStepState state)
    {
        RaiseEvent(new QuestStepStateChangedArgs(state, stepIndex, questId));
    }   
}
