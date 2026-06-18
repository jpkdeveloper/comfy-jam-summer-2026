using System.Collections;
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
        _Note.OnClosed += OnNoteClosed;
        _Note.Close();
    }
    private void OnDestroy()
    {
        PlayerController.OnInteractableSelect -= OnInteractableSelected;
        PlayerController.OnInteractableDeselect -= OnInteractableDeselected;
        _Note.OnClosed -= OnNoteClosed;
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

    [SerializeField] private float minReadDuration = 1f;

    private Coroutine _minReadRoutine;
    private bool _inMinReadWindow;
    private bool _pendingClose;

    public static void OpenNote(string content) => Instance.ShowNote(content, null);
    public static void OpenSpellNote(Spell spell) => Instance.ShowNote(null, spell);
    public static void CloseNote()
    {
        if (Instance._inMinReadWindow)
            Instance._pendingClose = true;
        else
            Instance._Note.Close();
    }

    private void ShowNote(string content, Spell spell)
    {
        if (_Note.IsVisible || _inMinReadWindow) return;

        if (content != null) _Note.SetNoteContent(content);
        if (spell   != null) _Note.SetSpell(spell);
        _Note.Open();

        if (_minReadRoutine != null) StopCoroutine(_minReadRoutine);
        _minReadRoutine = StartCoroutine(MinReadWindow());
    }

    private IEnumerator MinReadWindow()
    {
        _inMinReadWindow = true;
        yield return new WaitWhile(() => _Note.IsFading);
        yield return new WaitForSeconds(minReadDuration);
        _inMinReadWindow = false;

        if (_pendingClose)
        {
            _pendingClose = false;
            _Note.Close();
        }

        _minReadRoutine = null;
    }

    private void OnNoteClosed()
    {
        var current = PlayerController.Instance.CurrentInteractable;
        if (current is Note note)
            ShowNote(note.NoteContent, null);
        else if (current is SpellNote spellNote)
            ShowNote(null, spellNote.Spell);
    }
}
