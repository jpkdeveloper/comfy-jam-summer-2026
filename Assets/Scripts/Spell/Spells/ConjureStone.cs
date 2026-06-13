using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class ConjureStone : Spell
{
    [SerializeField] private float castDistance = 2f;
    [SerializeField] private float dropDelay = 0.5f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Weighted;
    [SerializeField] private LayerMask obstacleMask;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    public override void Init(GameObject source)
    {
        Vector3 origin  = transform.position;
        Vector3 forward = transform.forward;

        transform.position = Physics.Raycast(origin, forward, out RaycastHit hit, castDistance, obstacleMask)
            ? hit.point
            : origin + forward * castDistance;

        StartCoroutine(DropAfterDelay());
    }

    private IEnumerator DropAfterDelay()
    {
        yield return new WaitForSeconds(dropDelay);
        rb.isKinematic = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);
    }
}
