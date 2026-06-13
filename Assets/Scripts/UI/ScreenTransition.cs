using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenTransition : Singleton<ScreenTransition>
{
    private CanvasGroup _canvasGroup;

    protected override void Awake()
    {
        base.Awake();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
    }

    public IEnumerator TransitionOut(float duration)
    {
        yield return Transition(0f, 1f, duration);
        _canvasGroup.blocksRaycasts = true;
    }

    public IEnumerator TransitionIn(float duration)
    {
        yield return Transition(1f, 0f, duration);
        _canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator Transition(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        _canvasGroup.alpha = to;
    }
}
