using UnityEngine;

public interface IInteractionHandler
{
    public bool IsEnable { get; }

    void OnInteract();
    void OnSelect();
    void OnDeselect();

    // Override interaction text, return an empty string for defult text
    string GetInteractionOverrideText();
}