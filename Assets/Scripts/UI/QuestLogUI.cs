using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuestLogUI : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private VoidEventSO toggleJournal;
    [SerializeField] private QuestEventSO questStateChanged;
    [SerializeField] private VoidEventSO togglePlayerMovement;

    [Header("Quest log")]
    [SerializeField] private QuestLogScrollingList scrollingList;
    [SerializeField] private TextMeshProUGUI questDisplayNameText;
    [SerializeField] private TextMeshProUGUI questStatusText;
    [SerializeField] private TextMeshProUGUI questRequirementsText;
    [SerializeField] private TextMeshProUGUI questRewardsText;

    private GameObject contentParent;
    private Button firstSelectedButton;

    private void Awake()
    {
        contentParent = transform.GetChild(0).gameObject;

        contentParent.SetActive(false);
    }

    private void OnEnable()
    {
        toggleJournal.OnEventRaised += OnToggleJournal;
        questStateChanged.OnEventRaised += OnQuestStateChanged;
    }

    private void OnDisable()
    {
        toggleJournal.OnEventRaised -= OnToggleJournal;
        questStateChanged.OnEventRaised -= OnQuestStateChanged;
    }

    private void OnQuestStateChanged(Quest quest)
    {
        QuestLogButton questLogButton = scrollingList.CreateButtonIfNotExist(quest, () =>
        {
            SetQuestLogInfo(quest);
        });


        if (firstSelectedButton == null && questLogButton != null)
        {
            firstSelectedButton = questLogButton.Button;
        }
    }

    private void OnToggleJournal()
    {
        contentParent.SetActive(!contentParent.activeSelf);
        togglePlayerMovement.RaiseEvent();

        if(contentParent.activeSelf)
        {
            if (firstSelectedButton != null)
            {
                firstSelectedButton.Select();
            }
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void SetQuestLogInfo(Quest quest)
    {
        questDisplayNameText.text = quest.info.displayName;

        questStatusText.text = quest.GetFullStatusText();

        questRequirementsText.text = quest.GetRequirements();

        questRewardsText.text = quest.info.coinRewards.ToString() + " coins";
    }
}
