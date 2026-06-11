using UnityEngine;

public interface IInteractionHandler
{
    public bool IsEnable { get; }

    void OnInteract();
    void OnSelected();
    void OnDeselected();
}