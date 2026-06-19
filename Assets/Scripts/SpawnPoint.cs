using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color activeEmission   = Color.cyan;
    [SerializeField] private Color inactiveEmission = Color.black;
    [SerializeField] private float emissionFadeDuration = 0.5f;

    [SerializeField] private UnityEvent onActivated;
    [SerializeField] private UnityEvent onDeactivated;

    private static event UnityAction<SpawnPoint> OnCheckpointSet;

    private Material _material;
    private Coroutine _emissionFade;

    private void Awake()
    {
        if (_renderer != null)
        {
            _material = _renderer.material;
            _material.EnableKeyword("_EMISSION");
            _material.SetColor("_EmissionColor", inactiveEmission);
        }

        OnCheckpointSet += HandleCheckpointSet;
        onDeactivated.Invoke();
    }

    private void OnDestroy()
    {
        OnCheckpointSet -= HandleCheckpointSet;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IPlayer>(out _))
            Activate();
    }

    public void Activate()
    {
        LevelManager.Instance.SetCheckpoint(this);
        OnCheckpointSet?.Invoke(this);
        PlayerController.Instance.Resource.ApplyHeal(PlayerController.Instance.Resource.MaxHealth);
        PlayerController.Instance.Caster.RestoreMana();
    }

    private void HandleCheckpointSet(SpawnPoint active)
    {
        if (active == this)
        {
            SetEmission(true);
            onActivated.Invoke();
        }
        else
        {
            SetEmission(false);
            onDeactivated.Invoke();
        }
    }

    private void SetEmission(bool active)
    {
        if (_material == null) return;
        if (_emissionFade != null) StopCoroutine(_emissionFade);
        _emissionFade = StartCoroutine(FadeEmission(active ? activeEmission : inactiveEmission));
    }

    private IEnumerator FadeEmission(Color target)
    {
        Color from = _material.GetColor("_EmissionColor");
        float elapsed = 0f;
        while (elapsed < emissionFadeDuration)
        {
            elapsed += Time.deltaTime;
            _material.SetColor("_EmissionColor", Color.Lerp(from, target, elapsed / emissionFadeDuration));
            yield return null;
        }
        _material.SetColor("_EmissionColor", target);
        _emissionFade = null;
    }
}
