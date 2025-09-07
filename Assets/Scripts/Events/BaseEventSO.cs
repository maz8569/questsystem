using UnityEngine;
using UnityEngine.Events;

public abstract class BaseEventSO<T> : ScriptableObject
{
    public event UnityAction<T> OnEventRaised;
    public void RaiseEvent(T param)
    {
        OnEventRaised?.Invoke(param);
    }
}
