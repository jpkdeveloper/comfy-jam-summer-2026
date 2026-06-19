using UnityEngine;

public class Dash : Spell
{
    [SerializeField] private float force       = 20f;
    [SerializeField] private float upwardForce = 5f;
    [SerializeField] private float healthCost  = 1f;

    public override void Init(GameObject source)
    {
        Vector3 direction = source.transform.forward;
        direction.y = 0f;
        direction.Normalize();

        Vector3 impulse = direction * force + Vector3.up * upwardForce;

        if (source.TryGetComponent<PlayerController>(out var player))
            player.ApplyImpulse(impulse);

        if (source.TryGetComponent<IEntity>(out var entity))
            entity.ApplyDamage(healthCost, Vector3.zero);

        Destroy(gameObject);
    }
}
