using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class StoryText : MonoBehaviour
{
    [TextArea(3, 6)]
    [SerializeField] private string[] pages;

    [SerializeField] private float charDelay = 0.04f;
    [SerializeField] private float punctuationDelay = 0.3f;
    [SerializeField] private float pageEndDelay = 1.5f;

    private TMP_Text _text;
    private WaitForSeconds _charWait;
    private WaitForSeconds _punctuationWait;
    private WaitForSeconds _pageEndWait;
    private Coroutine _playback;

    public event Action OnComplete;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _charWait = new WaitForSeconds(charDelay);
        _punctuationWait = new WaitForSeconds(punctuationDelay);
        _pageEndWait = new WaitForSeconds(pageEndDelay);
    }

    public void Play()
    {
        if (_playback != null) StopCoroutine(_playback);
        _playback = StartCoroutine(Playback());
    }

    public void Stop()
    {
        if (_playback == null) return;
        StopCoroutine(_playback);
        _playback = null;
    }

    private IEnumerator Playback()
    {
        foreach (var page in pages)
        {
            _text.text = page;
            _text.maxVisibleCharacters = 0;

            for (int i = 0; i < page.Length; i++)
            {
                _text.maxVisibleCharacters = i + 1;
                yield return page[i] is ',' or '.' ? _punctuationWait : _charWait;
            }

            yield return _pageEndWait;
        }

        _playback = null;
        OnComplete?.Invoke();
    }
}
