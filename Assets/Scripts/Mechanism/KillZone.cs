using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IPlayer>(out _))
            PlayerController.Instance.TriggerDeath();
    }
}
