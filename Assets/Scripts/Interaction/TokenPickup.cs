using System.Collections;
using UnityEngine;

public class TokenPickup : MonoBehaviour
{
    private bool _collected;

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        if (!other.TryGetComponent<IPlayer>(out var player)) return;
        _collected = true;
        player.Collectables.AddToken();
        Destroy(gameObject);
    }
}
