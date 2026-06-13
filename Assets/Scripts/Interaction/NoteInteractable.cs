using UnityEngine;

public class NoteInteractable : MonoBehaviour, IInteractionHandler
{
    public bool IsEnable => true;

    //public bool IsReading;

    [TextArea(20, 10)]
    public string NoteContent;


    public void OnInteract(IPlayer interactor)
    {
        //PlayerHud.OpenNote(NoteContent);
       // PlayerHud.SetInteractionText(" ");
        //IsReading = true;
    }

    public void OnSelect()
    {
        PlayerHud.OpenNote(NoteContent);
        //PlayerHud.SetInteractionText(" ");
    }

    public void OnDeselect()
    {
        PlayerHud.CloseNote();
        //IsReading = false;
    }

    public string GetInteractionOverrideText()
    {
        return " ";
        //return "Press E To Read";
    }
}
