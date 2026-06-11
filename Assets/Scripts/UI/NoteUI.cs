using UnityEngine;
using TMPro;
public class NoteUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _NoteContent;

    public void SetNoteContent(string content)
    {
        _NoteContent.SetText(content);
    }
}
