using UnityEngine;

public class ElementPickup : MonoBehaviour
{
    [SerializeField] private Element element;

    private bool _collected;

    public AudioClip Audio;

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        if (!other.TryGetComponent<IPlayer>(out var player)) return;
        _collected = true;
        player.Collectables.UnlockElement(element);

        AudioManager.PlayAudio(Audio);
        Destroy(gameObject);
    }
}
