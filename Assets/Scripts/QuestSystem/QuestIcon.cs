using UnityEngine;

public class QuestIcon : MonoBehaviour
{
    [SerializeField] private GameObject reqNotMetIcon;
    [SerializeField] private GameObject canStartIcon;
    [SerializeField] private GameObject inProgressIcon;
    [SerializeField] private GameObject canFinishIcon;

    public void SetState(QuestState state, bool startPoint, bool endPoint)
    {
        reqNotMetIcon.SetActive(false);
        canStartIcon.SetActive(false);
        inProgressIcon.SetActive(false);
        canFinishIcon.SetActive(false);

        switch(state)
        {
            case QuestState.REQUIREMENTS_NOT_MET:
                if (startPoint) reqNotMetIcon.SetActive(true);
                break;
            case QuestState.CAN_START:
                if (startPoint) canStartIcon.SetActive(true);
                break;
            case QuestState.IN_PROGRESS:
                if(endPoint) inProgressIcon.SetActive(true);
                break;
            case QuestState.CAN_FINISH:
                if(endPoint) canFinishIcon.SetActive(true);
                break;
            default:
                break;
                
        }
    }
}
