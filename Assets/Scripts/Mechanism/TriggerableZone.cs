using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerableZone : MonoBehaviour
{
    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;
    [SerializeField] private UnityEvent onComplete;

    [SerializeField] private TriggerFlags acceptFlags = TriggerFlags.Weighted;
    [SerializeField] private float closeDelay = 0f;
    [SerializeField] private float holdDuration = 0f;

    public bool IsActive { get; private set; }
    public float HoldProgress => holdDuration > 0f ? Mathf.Clamp01(_holdElapsed / holdDuration) : 0f;

    private readonly HashSet<Collider> _occupants = new();
    private Coroutine _closeTimer;
    private float _holdElapsed;
    private bool _completed;

    private void Update()
    {
        if (_occupants.Count == 0) return;

        if (_occupants.RemoveWhere(c => c == null) > 0 && _occupants.Count == 0)
        {
            ScheduleDeactivate();
            return;
        }

        if (_completed || holdDuration <= 0f) return;

        _holdElapsed += Time.deltaTime;
        if (_holdElapsed >= holdDuration)
        {
            _completed = true;
            onComplete.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<TriggerSource>(out var src) || (src.flags & acceptFlags) == 0) return;
        if (_closeTimer != null) { StopCoroutine(_closeTimer); _closeTimer = null; }
        bool wasEmpty = _occupants.Count == 0;
        _occupants.Add(other);
        if (wasEmpty) Activate();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!_occupants.Remove(other)) return;
        if (_occupants.Count == 0) ScheduleDeactivate();
    }

    private void OnDisable()
    {
        _occupants.Clear();
        if (_closeTimer != null) { StopCoroutine(_closeTimer); _closeTimer = null; }
        Deactivate();
    }

    private void ScheduleDeactivate()
    {
        if (closeDelay <= 0f) { Deactivate(); return; }
        if (_closeTimer != null) StopCoroutine(_closeTimer);
        _closeTimer = StartCoroutine(DeactivateAfterDelay());
    }

    private IEnumerator DeactivateAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay);
        _closeTimer = null;
        Deactivate();
    }

    private void Activate()
    {
        IsActive = true;
        onActivate.Invoke();
    }

    private void Deactivate()
    {
        _holdElapsed = 0f;
        IsActive = false;
        onDeactivate.Invoke();
    }
}
