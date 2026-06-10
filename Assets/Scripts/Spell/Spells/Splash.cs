using UnityEngine;

public class Splash : Spell
{
    [SerializeField] private float radius = 2f;
    [SerializeField] private LayerMask targetMask;

    private readonly Collider[] _hitBuffer = new Collider[16];

    public override void Init(ICaster source)
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hitBuffer, targetMask);

        for (int i = 0; i < count; i++)
        {
            if (_hitBuffer[i].TryGetComponent<IEntity>(out var entity))
                entity.StatusEffectsManager.Add(new Drench(entity));

            if (_hitBuffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(TriggerFlags.Drench);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
        Gizmos.DrawSphere(transform.position, radius);
        Gizmos.color = new Color(0f, 0.5f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
