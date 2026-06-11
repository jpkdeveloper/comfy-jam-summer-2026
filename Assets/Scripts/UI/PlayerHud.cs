using TMPro;
using UnityEngine;

public class PlayerHud : StaticInstance<PlayerHud>
{
    [SerializeField]
    private TMP_Text _InteractionText;

    [SerializeField]
    private NoteUI _Note;

    [SerializeField]
    private string _DefualtInteractionText = "Press E To Interact";

    private void Start()
    {
        PlayerController.OnInteractableSelect += OnInteractableSelected;
        PlayerController.OnInteractableDeselect += OnInteractableDeselected;
        _InteractionText.gameObject.SetActive(false);
        _CloseNote();
    }
    private void OnDestroy()
    {
        PlayerController.OnInteractableSelect -= OnInteractableSelected;
        PlayerController.OnInteractableDeselect -= OnInteractableDeselected;
    }


    private void OnInteractableSelected(IInteractionHandler target)
    {
        _InteractionText.SetText(_DefualtInteractionText);
        if(target.GetInteractionOverrideText().Length != 0)
        {
            _InteractionText.SetText(target.GetInteractionOverrideText());
        }
        _InteractionText.gameObject.SetActive(true);
    }
    private void OnInteractableDeselected()
    {
        _InteractionText.gameObject.SetActive(false);
    }
    public static void SetInteractionText(string text)
    {
        if (text.Length != 0)
        {
            Instance?._InteractionText.SetText(text);
        }
    }


    private void _OpenNote(string noteContent)
    {
        _Note.SetNoteContent(noteContent);
        _Note.gameObject.SetActive(true);
    }
    public static void OpenNote(string noteContent)
    {
        Instance?._OpenNote(noteContent);
    }


    private void _CloseNote()
    {
        _Note.gameObject.SetActive(false);
    }
    public static void CloseNote()
    {
        Instance?._CloseNote();
    }
}
