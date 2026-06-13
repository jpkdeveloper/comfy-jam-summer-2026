using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenTransition : Singleton<ScreenTransition>
{
    [SerializeField] private float duration = 0.5f;

    private CanvasGroup _canvasGroup;

    protected override void Awake()
    {
        base.Awake();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.blocksRaycasts = false;
    }

    public IEnumerator TransitionOut()
    {
        yield return Transition(0f, 1f);
        _canvasGroup.blocksRaycasts = true;
    }

    public IEnumerator TransitionIn()
    {
        yield return Transition(1f, 0f);
        _canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator Transition(float from, float to)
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
