using UnityEngine;

public class Token : MonoBehaviour, IInteractionHandler
{
    public bool IsEnable => true;

    public void OnInteract(IPlayer interactor)
    {
        interactor.Collectables.AddToken();
        Destroy(gameObject);
    }

    public void OnSelect() { }
    public void OnDeselect() { }
    public string GetInteractionOverrideText() => "Pick up Token";
}
