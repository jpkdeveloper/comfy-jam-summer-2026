using UnityEngine;

public class InteractiveTriggerable : Triggerable, IInteractionHandler
{
    public bool IsEnable => true;

    public string InteractionTextOverride = "";

    public virtual string GetInteractionOverrideText()
    {
        return InteractionTextOverride;
    }


    public virtual void OnInteract(IPlayer interactor)
    {
        
    }

    public virtual void OnDeselect()
    {
        
    }
    public virtual void OnSelect()
    {
        
    }
}
