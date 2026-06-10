using UnityEngine;
using UnityEngine.Events;

public class Triggerable : MonoBehaviour
{
    [SerializeField] private TriggerFlags activateFlags;
    [SerializeField] private TriggerFlags deactivateFlags;

    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;

    public bool TryTrigger(TriggerFlags flag)
    {
        if ((activateFlags & flag) != 0)
        {
            onActivate.Invoke();
            return true;
        }

        if ((deactivateFlags & flag) != 0)
        {
            onDeactivate.Invoke();
            return true;
        }

        return false;
    }
}
