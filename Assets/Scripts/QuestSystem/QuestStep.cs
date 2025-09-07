using UnityEngine;

public abstract class QuestStep : MonoBehaviour
{
    [SerializeField] private StringEventSO advanceQuest;
    [SerializeField] private QuestStepStateChangedSO questStepStateChanged;

    private bool isFinished = false;
    private string questId;
    private int stepIndex;

    public void InitializeQuestStep(string questId, int stepIndex, string questStepState)
    {
        this.questId = questId;
        this.stepIndex = stepIndex;
        if (questStepState != null && questStepState != "")
        {
            SetQuestStepState(questStepState);
        }
    }

    protected void FinishQuestStep()
    {
        if (isFinished) return;

        isFinished = true;
        advanceQuest.RaiseEvent(questId);
        Destroy(gameObject);
    }

    protected void ChangeState(string newState, string newStatus)
    {
        questStepStateChanged.RaiseEvent(questId, stepIndex, new QuestStepState(newState, newStatus));
    }

    protected abstract void SetQuestStepState(string state);
}
