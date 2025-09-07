using UnityEngine;

public class Quest
{
    public QuestInfoSO info;
    public QuestState state;
    private int currentQuestStepIndex;
    private readonly QuestStepState[] questStepStates;

    public Quest(QuestInfoSO info)
    {
        this.info = info;
        state = QuestState.REQUIREMENTS_NOT_MET;
        currentQuestStepIndex = 0;
        questStepStates = new QuestStepState[info.questStepPrefabs.Length];
        for (int i = 0; i < questStepStates.Length; i++)
        {
            questStepStates[i] = new QuestStepState();
        }
    }

    public Quest(QuestInfoSO questInfo, QuestState questState, int currentQuestStepIndex, QuestStepState[] questStepStates)
    {
        info = questInfo;
        state = questState;
        this.currentQuestStepIndex = currentQuestStepIndex;
        this.questStepStates = questStepStates;

        if (this.questStepStates.Length != info.questStepPrefabs.Length)
        {
            Debug.LogWarning("Quest Step Prefabs and Quest Step States are "
                + "of different lengths. QuestId: " + info.id);
        }
    }

    public void MoveToNextStep()
    {
        currentQuestStepIndex++;
    }

    public bool CurrentStepExists()
    {
        return currentQuestStepIndex < info.questStepPrefabs.Length;
    }

    public void InstantiateCurrentQuestStep(Transform parentTransform)
    {
        GameObject questStepPrefab = GetCurrentQuestStepPrefab();
        if (questStepPrefab != null)
        {
            QuestStep questStep = Object.Instantiate(questStepPrefab, parentTransform).GetComponent<QuestStep>();
            questStep.InitializeQuestStep(info.id, currentQuestStepIndex, questStepStates[currentQuestStepIndex].State);
        }
    }

    private GameObject GetCurrentQuestStepPrefab()
    {
        GameObject currentQuestStep = null;
        if (CurrentStepExists())
        {
            currentQuestStep = info.questStepPrefabs[currentQuestStepIndex];
        }
        else
        {
            Debug.LogWarning("Current quest step index " + currentQuestStepIndex + " out of range " + info.id);
        }

        return currentQuestStep;
    }

    public void StoreQuestStepState(QuestStepState questStepState, int stepIndex)
    {
        if (stepIndex < questStepStates.Length)
        {
            questStepStates[stepIndex].State = questStepState.State;
            questStepStates[stepIndex].Status = questStepState.Status;
        }
        else
        {
            Debug.LogWarning("Tried to access quest step data, but stepIndex was out of range: "
                + "Quest Id = " + info.id + ", Step Index = " + stepIndex);
        }
    }

    public string GetFullStatusText()
    {
        string result = "";

        switch (state)
        {
            case QuestState.REQUIREMENTS_NOT_MET:
                result = "Requirements need to be fulfilled.";
                break;
            case QuestState.CAN_START:
                result = "Can start the quest!";
                break;
            default:
                for (int i = 0; i < currentQuestStepIndex; i++)
                {
                    result += "<s>" + questStepStates[i].Status + "</s>\n";
                }

                if (CurrentStepExists())
                {
                    result += questStepStates[currentQuestStepIndex].Status;
                }
                break;
        }

        return result;
    }

    public string GetRequirements()
    {
        string result = "";

        foreach(QuestInfoSO prerequisite in info.prerequisiteQuests)
        {
            result += prerequisite.displayName + "\n";
        }

        return result;
    }

    public int ClaimRewards()
    {
        return info.coinRewards;
    }
}
