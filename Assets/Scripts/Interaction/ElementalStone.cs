using UnityEngine;

public class ElementalStone : MonoBehaviour, IInteractionHandler
{
    [SerializeField] private Element element;

    public bool IsEnable => true;

    public void OnInteract(IPlayer interactor)
    {
        interactor.Collectables.UnlockElement(element);
        Destroy(gameObject);
    }

    public void OnSelect() { }
    public void OnDeselect() { }
    public string GetInteractionOverrideText() => $"Pick up {element} Stone";
}
