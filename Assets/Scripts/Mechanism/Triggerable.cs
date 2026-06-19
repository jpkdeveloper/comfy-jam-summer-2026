using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Triggerable : MonoBehaviour
{
    [field: SerializeField] public bool IsActive { get; private set; }

    [SerializeField] private TriggerFlags activateFlags;
    [SerializeField] private TriggerFlags deactivateFlags;
    [SerializeField] private float duration = 0f;
    [SerializeField] private float _audioDistance = 20f;
    public float AudioDistance => _audioDistance;

    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;

    private Coroutine _timer;

    private void Awake()
    {
        if (IsActive) onActivate.Invoke();
        else onDeactivate.Invoke();
    }

    public void Activate()
    {
        IsActive = true;
        onActivate.Invoke();
        RestartTimer();
    }

    public void Deactivate()
    {
        if (_timer != null) { StopCoroutine(_timer); _timer = null; }
        IsActive = false;
        onDeactivate.Invoke();
    }

    private void RestartTimer()
    {
        if (duration <= 0f) return;
        if (_timer != null) StopCoroutine(_timer);
        _timer = StartCoroutine(DeactivateAfterDelay());
    }

    private IEnumerator DeactivateAfterDelay()
    {
        yield return new WaitForSeconds(duration);
        _timer = null;
        Deactivate();
    }

    public bool TryTrigger(TriggerFlags flag)
    {
        if ((activateFlags & flag) != 0)
        {
            IsActive = true;
            onActivate.Invoke();
            RestartTimer();
            return true;
        }

        if ((deactivateFlags & flag) != 0)
        {
            IsActive = false;
            onDeactivate.Invoke();
            return true;
        }

        return false;
    }

    public void PlaySound(AudioClip audio)
    {
        AudioManager.PlayAudio(audio, transform.position, _audioDistance);
    }
}
