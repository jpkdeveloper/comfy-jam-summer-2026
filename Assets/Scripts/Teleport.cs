using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField] private SpawnPoint target;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player)) return;
        player.Teleport(target.transform.position, target.transform.rotation);
    }
}
