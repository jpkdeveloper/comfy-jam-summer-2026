using UnityEngine;

public class Note : MonoBehaviour, IInteractionHandler
{
    public bool IsEnable => true;

    //public bool IsReading;

    [TextArea(20, 10)]
    public string NoteContent;


    public void OnInteract(IPlayer interactor)
    {

    }

    public void OnSelect()
    {
        PlayerHud.OpenNote(NoteContent);
        if(PlayerController.Instance)
            PlayerController.Instance.IsReading = true;


    }

    public void OnDeselect()
    {
        PlayerHud.CloseNote();
        if (PlayerController.Instance)
            PlayerController.Instance.IsReading = false;
    }

    public string GetInteractionOverrideText()
    {
        return " ";
    }
}
