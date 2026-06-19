using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HeartPickup : MonoBehaviour
{
    [SerializeField] private float healAmount = 2f;
    [SerializeField] private float respawnTime = 10f;
    [SerializeField] private float fadeDuration = 0.5f;

    private SpriteRenderer _sprite;
    private bool _available = true;

    private void Awake() => _sprite = GetComponent<SpriteRenderer>();

    public AudioClip Audio;

    private void OnTriggerEnter(Collider other)
    {
        if (!_available) return;
        if (!other.TryGetComponent<IPlayer>(out var player)) return;
        player.Resource.ApplyHeal(healAmount);
        _available = false;
        AudioManager.PlayAudio(Audio);
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return StartCoroutine(Fade(1f, 0f));
        yield return new WaitForSeconds(respawnTime);
        yield return StartCoroutine(Fade(0f, 1f));
        _available = true;
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        Color color = _sprite.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(from, to, elapsed / fadeDuration);
            _sprite.color = color;
            yield return null;
        }
        color.a = to;
        _sprite.color = color;
    }
}
