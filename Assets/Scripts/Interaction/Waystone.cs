using UnityEngine;

public class Waystone : MonoBehaviour
{
    [SerializeField] private Transform destination;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<IPlayer>(out var player)) return;
        player.Teleport(destination.position, destination.rotation);
    }
}
