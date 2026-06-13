using UnityEngine;

public class Rain : Spell
{
    [SerializeField] private float castDistance = 1f;
    [SerializeField] private float drenchInterval = 0.5f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Drench | TriggerFlags.Grow;
    [SerializeField] private Vector3 boxHalfExtents = new(1f, 2f, 1f);
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask entityMask;

    private float _drenchElapsed;
    private readonly Collider[] _hitBuffer = new Collider[16];

    public override void Init(GameObject source)
    {
        Vector3 origin  = transform.position;
        Vector3 forward = transform.forward;

        transform.position = Physics.Raycast(origin, forward, out RaycastHit hit, castDistance, obstacleMask)
            ? hit.point
            : origin + forward * castDistance;
    }

    protected override void OnUpdate(float dt)
    {
        _drenchElapsed += dt;
        if (_drenchElapsed < drenchInterval) return;
        _drenchElapsed = 0f;

        Vector3 center = transform.position - Vector3.up * boxHalfExtents.y;
        int count = Physics.OverlapBoxNonAlloc(center, boxHalfExtents, _hitBuffer, Quaternion.identity, entityMask);

        for (int i = 0; i < count; i++)
        {
            if (_hitBuffer[i].TryGetComponent<IEntity>(out var entity))
                entity.StatusEffectsHandler.Add(new Drench(entity));

            if (_hitBuffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(catalystFlags);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
        Vector3 center = transform.position - Vector3.up * boxHalfExtents.y;
        Gizmos.DrawCube(center, boxHalfExtents * 2f);

        Gizmos.color = new Color(0f, 0.5f, 1f, 0.8f);
        Gizmos.DrawWireCube(center, boxHalfExtents * 2f);
    }
}
