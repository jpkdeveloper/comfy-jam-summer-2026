using UnityEngine;

public class Gust : Spell
{
    [SerializeField] private float range = 5f;
    [SerializeField] private float radius = 3f;
    [SerializeField] private float knockbackForce = 15f;
    [SerializeField] private float rigidbodyForce = 10f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Force | TriggerFlags.Douse;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask affectedLayers;


    private static readonly Collider[] Buffer = new Collider[32];

    public override void Init(GameObject source)
    {
        Vector3 origin  = transform.position;
        Vector3 direction = transform.forward;

        Vector3 center = Physics.Raycast(origin, direction, out RaycastHit hit, range, obstacleMask)
            ? hit.point
            : origin + direction * range;

        int count = Physics.OverlapSphereNonAlloc(center, radius, Buffer, affectedLayers);
        for (int i = 0; i < count; i++)
        {
            if (Buffer[i].TryGetComponent<IEntity>(out var entity))
                entity.ApplyDamage(0f, direction * knockbackForce);

            if (Buffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(catalystFlags);

            if (Buffer[i].attachedRigidbody != null && !Buffer[i].attachedRigidbody.isKinematic)
                Buffer[i].attachedRigidbody.AddForce(direction * rigidbodyForce, ForceMode.Impulse);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 1f, 0.5f, 0.3f);
        Gizmos.DrawSphere(transform.position + transform.forward * range, radius);
        Gizmos.color = new Color(0.5f, 1f, 0.5f, 0.8f);
        Gizmos.DrawWireSphere(transform.position + transform.forward * range, radius);
    }

    protected override void OnUpdate(float dt) { }
}
