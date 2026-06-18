using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class NoteUI : MonoBehaviour
{
    [Header("Children")]
    [SerializeField] private GameObject noteChild;
    [SerializeField] private GameObject spellNoteChild;

    [Header("Note")]
    [SerializeField] private TMP_Text noteContent;
    [SerializeField] private float fadeDuration = 0.3f;

    [Header("Spell Note")]
    [SerializeField] private TMP_Text spellNameLabel;
    [SerializeField] private Image[] cells = new Image[SpellGrid.Size];
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite earthSprite;
    [SerializeField] private Sprite airSprite;
    [SerializeField] private Sprite fireSprite;

    private CanvasGroup _canvasGroup;
    private Coroutine _fade;

    public event Action OnClosed;

    public bool IsVisible { get; private set; }
    public bool IsFading => _fade != null;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;
    }

    public void SetNoteContent(string content)
    {
        noteContent.SetText(content);
        noteChild.SetActive(true);
        spellNoteChild.SetActive(false);
    }

    public void SetSpell(Spell spell)
    {
        if (spellNameLabel != null) spellNameLabel.SetText(spell.SpellName);
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == null) continue;
            Element el = spell.Recipe[i];
            cells[i].sprite = el switch
            {
                Element.Water => waterSprite,
                Element.Earth => earthSprite,
                Element.Air   => airSprite,
                Element.Fire  => fireSprite,
                _             => null,
            };
            cells[i].color = el == Element.None ? new Color(1f, 1f, 1f, 0f) : Color.white;
        }
        spellNoteChild.SetActive(true);
        noteChild.SetActive(false);
    }

    public void Open()
    {
        if (_fade != null) StopCoroutine(_fade);
        gameObject.SetActive(true);
        IsVisible = true;
        _fade = StartCoroutine(Fade(_canvasGroup.alpha, 1f));
    }

    public void Close()
    {
        if (!IsVisible) return;
        if (_fade != null) StopCoroutine(_fade);
        _fade = StartCoroutine(FadeOut());
    }

    private IEnumerator Fade(float from, float to)
    {
        float dist = Mathf.Abs(to - from);
        if (dist < 0.001f) { _canvasGroup.alpha = to; _fade = null; yield break; }
        float duration = fadeDuration * dist;
        float elapsed = 0f;
        _canvasGroup.alpha = from;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        _canvasGroup.alpha = to;
        _fade = null;
    }

    private IEnumerator FadeOut()
    {
        yield return StartCoroutine(Fade(_canvasGroup.alpha, 0f));
        IsVisible = false;
        gameObject.SetActive(false);
        OnClosed?.Invoke();
    }
}
