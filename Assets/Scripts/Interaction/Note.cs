using UnityEngine;

public class Note : MonoBehaviour, IInteractionHandler
{
    public bool IsEnable => true;

    //public bool IsReading;

    [TextArea(20, 10)]
    public string NoteContent;

    public void OnInteract(IPlayer interactor) { }

    public void OnSelect()
    {
        if (!PlayerController.Instance.IsCrafting)
        {
            PlayerHud.OpenNote(NoteContent);
            PlayerController.Instance.IsReading = true;
        }
    }

    public void OnDeselect()
    {
        PlayerHud.CloseNote();
        PlayerController.Instance.IsReading = false;
    }

    public string GetInteractionOverrideText()
    {
        return " ";
    }
}
