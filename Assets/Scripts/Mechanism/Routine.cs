using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Routine : MonoBehaviour
{
    [SerializeField] private bool isActive = true;
    [SerializeField] private float activeTime = 1f;
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float initialDelay = 0f;

    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;

    private Coroutine _routine;

    private void OnEnable() { if (isActive) StartRoutine(); }

    private void OnDisable() { StopRoutine(); }

    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        if (isActive) StartRoutine();
        else StopRoutine();
    }

    public void StartRoutine()
    {
        if (!gameObject.activeInHierarchy) return;
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Run());
    }

    public void StopRoutine()
    {
        if (_routine != null) { StopCoroutine(_routine); _routine = null; }
        onDeactivate.Invoke();
    }

    private IEnumerator Run()
    {
        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            onActivate.Invoke();
            yield return new WaitForSeconds(activeTime);
            onDeactivate.Invoke();
            yield return new WaitForSeconds(inactiveTime);
        }
    }
}
