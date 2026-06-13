using UnityEngine;

public class BounceInteraction : MonoBehaviour, IInteractionHandler
{
    bool IInteractionHandler.IsEnable => true;

    public void OnInteract(IPlayer interactor)
    {
        interactor.ApplyImpulse(Vector3.up * 100.0f);

        //throw new System.NotImplementedException();

        //interactor.
    }

    string IInteractionHandler.GetInteractionOverrideText()
    {
        return "Bounce";
    }

    void IInteractionHandler.OnDeselect()
    {
        
    }

    void IInteractionHandler.OnSelect()
    {
        
    }
}
