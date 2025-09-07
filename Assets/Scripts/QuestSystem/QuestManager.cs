using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private AssetLabelReference questReference;

    [Header("Events")]
    [SerializeField] private StringEventSO startQuest;
    [SerializeField] private StringEventSO advanceQuest;
    [SerializeField] private StringEventSO finishQuest;
    [SerializeField] private QuestEventSO questStateChanged;
    [SerializeField] private QuestStepStateChangedSO stepStateChanged;
    [SerializeField] private InventoryEventSO collectItem;

    private Dictionary<string, Quest> questMap = new();

    private void Awake()
    {
        CreateQuestMap();
    }

    private void Start()
    {
        Invoke("CheckQuests", 0.1f);
    }

    private void OnEnable()
    {
        startQuest.OnEventRaised += StartQuest;
        advanceQuest.OnEventRaised += AdvanceQuest;
        finishQuest.OnEventRaised += FinishQuest;
        stepStateChanged.OnEventRaised += OnStepStateChanged;
    }

    private void OnDisable()
    {
        startQuest.OnEventRaised -= StartQuest;
        advanceQuest.OnEventRaised -= AdvanceQuest;
        finishQuest.OnEventRaised -= FinishQuest;
        stepStateChanged.OnEventRaised -= OnStepStateChanged;
    }

    private void StartQuest(string questID)
    {
        Quest quest = GetQuestById(questID);

        if (quest.state != QuestState.CAN_START) return;

        quest.InstantiateCurrentQuestStep(transform);
        ChangeQuestState(quest, QuestState.IN_PROGRESS);
    }

    private void AdvanceQuest(string questID)
    {
        Quest quest = GetQuestById(questID);
        quest.MoveToNextStep();

        if (quest.CurrentStepExists())
        {
            quest.InstantiateCurrentQuestStep(transform);
        }
        else
        {
            if (quest.info.autoCompleteOnFinishSteps)
            {
                FinishQuest(questID);
            }
            else
            {
                ChangeQuestState(quest, QuestState.CAN_FINISH);

            }
        }
    }

    private void FinishQuest(string questID)
    {
        Quest quest = GetQuestById(questID);
        ClaimRewards(quest);
        ChangeQuestState(quest, QuestState.FINISHED);

        CheckQuests();
    }

    private void ClaimRewards(Quest quest)
    {
        collectItem.RaiseEvent((CollectableType.Coin, quest.ClaimRewards()));
    }

    private void ChangeQuestState(Quest quest, QuestState questState)
    {
        quest.state = questState;
        questStateChanged.RaiseEvent(quest);

        Debug.Log(quest.info.displayName + " " + quest.state);
    }

    private void CreateQuestMap()
    {
        Addressables.LoadAssetsAsync<QuestInfoSO>(questReference, (questInfo) =>
        {
            if (questMap.ContainsKey(questInfo.id))
            {
                Debug.LogWarning("Duplicate id found when creating map: " + questInfo.id);
            }

            Quest newQuest = new(questInfo);
            questMap.Add(questInfo.id, newQuest);
            ChangeQuestState(newQuest, QuestState.REQUIREMENTS_NOT_MET);
        });
    }

    private Quest GetQuestById(string id)
    {
        Quest quest = questMap[id];
        if (quest == null) Debug.LogError("No such quest with id: " + id);
        return quest;
    }

    private void CheckRequirementsMet(Quest quest)
    {
        bool meetReq = true;

        foreach (QuestInfoSO prereq in quest.info.prerequisiteQuests)
        {
            if (GetQuestById(prereq.id).state != QuestState.FINISHED)
            {
                meetReq = false;
                break;
            }
        }

        if (meetReq && quest.state == QuestState.REQUIREMENTS_NOT_MET) ChangeQuestState(quest, QuestState.CAN_START);

    }

    private void CheckQuests()
    {
        foreach(Quest quest in questMap.Values)
        {
            CheckRequirementsMet(quest);
        }
    }

    private void OnStepStateChanged(QuestStepStateChangedArgs param)
    {
        Quest quest = GetQuestById(param.questId);
        quest.StoreQuestStepState(param.state, param.stepIndex);
        ChangeQuestState(quest, quest.state);
    }

}
