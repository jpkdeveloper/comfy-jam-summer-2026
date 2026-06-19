using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DamageVignette : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private Color damageColor = Color.red;

    private Vignette _vignette;
    private Color _baseColor;
    private Coroutine _flash;

    private void Awake()
    {
        _volume.profile.TryGet(out _vignette);
        _baseColor = _vignette.color.value;
    }

    private void OnEnable()  => PlayerController.Instance.Resource.OnDamage += Flash;
    private void OnDisable() => PlayerController.Instance.Resource.OnDamage -= Flash;

    private void Flash()
    {
        if (_flash != null) StopCoroutine(_flash);
        _flash = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float half = duration * 0.5f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / half)
        {
            _vignette.color.value = Color.Lerp(_baseColor, damageColor, t);
            yield return null;
        }
        for (float t = 0f; t < 1f; t += Time.deltaTime / half)
        {
            _vignette.color.value = Color.Lerp(damageColor, _baseColor, t);
            yield return null;
        }
        _vignette.color.value = _baseColor;
        _flash = null;
    }
}
