using UnityEngine.Events;
using UnityEngine;

[CreateAssetMenu(fileName = "VoidEventSO", menuName = "Events/VoidEventSO")]
public class VoidEventSO : ScriptableObject
{
    public event UnityAction OnEventRaised;
    public void RaiseEvent()
    {
        OnEventRaised?.Invoke();
    }
}
