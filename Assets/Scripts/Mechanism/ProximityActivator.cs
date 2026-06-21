using System.Collections;
using UnityEngine;

public class ProximityActivator : MonoBehaviour
{
    [SerializeField] private float activationRadius = 20f;
    [SerializeField] private float checkInterval = 0.5f;
    [SerializeField] private GameObject[] targets;

    private bool _isActive = true;

    private void OnEnable()
    {
        StartCoroutine(Check());
    }

    private IEnumerator Check()
    {
        var wait = new WaitForSeconds(checkInterval);
        while (true)
        {
            float dist = Vector3.Distance(transform.position, PlayerController.Instance.Transform.position);
            bool inRange = dist <= activationRadius;

            if (inRange != _isActive)
            {
                _isActive = inRange;
                foreach (var target in targets)
                    target.SetActive(_isActive);
            }

            yield return wait;
        }
    }

    private void Start()
    {
        float dist = Vector3.Distance(transform.position, PlayerController.Instance.Transform.position);
        _isActive = dist <= activationRadius;
        foreach (var target in targets)
            target.SetActive(_isActive);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
        Gizmos.DrawSphere(transform.position, activationRadius);
        Gizmos.color = new Color(1f, 1f, 0f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, activationRadius);
    }
}
