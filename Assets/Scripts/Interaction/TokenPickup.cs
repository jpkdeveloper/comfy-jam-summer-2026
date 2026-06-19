using System.Collections;
using UnityEngine;

public class TokenPickup : MonoBehaviour
{
    private bool _collected;
    public AudioClip Audio;
    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        if (!other.TryGetComponent<IPlayer>(out var player)) return;
        _collected = true;
        player.Collectables.AddToken();
        AudioManager.PlayAudio(Audio);
        Destroy(gameObject);
    }
}
