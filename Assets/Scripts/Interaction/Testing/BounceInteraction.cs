using UnityEngine;

public class BounceInteraction : MonoBehaviour, IInteractionHandler
{
    bool IInteractionHandler.IsEnable => true;

    public void OnInteract(IPlayer interactor)
    {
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

    //void IInteractionHandler.OnInteract(GameObject instigator)
    //{
    //    if(instigator.TryGetComponent<PlayerController>(out var controller))
    //    {
    //        controller.ApplyImpulse(Vector3.up * 100.0f);
    //    }
    //}

    void IInteractionHandler.OnSelect()
    {
        
    }
}
