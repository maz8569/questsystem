using UnityEngine;

[CreateAssetMenu(fileName = "QuestInfoSO", menuName = "Quests/QuestInfoSO")]
public class QuestInfoSO : ScriptableObject
{
    [field: SerializeField] public string id { get; private set; }

    [Header("General")]
    public string displayName;
    public bool autoCompleteOnFinishSteps;

    [Header("Requirements")]
    public QuestInfoSO[] prerequisiteQuests;

    [Header("Steps")]
    public GameObject[] questStepPrefabs;

    public int coinRewards;

    private void OnValidate()
    {
#if UNITY_EDITOR
        id = name;
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
