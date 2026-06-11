using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Gust : Spell
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Force | TriggerFlags.Douse;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void Init(ICaster source)
    {
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent<IEntity>(out var entity))
            entity.ApplyDamage(0f, transform.forward * knockbackForce, IEntity.DamageType.Range);

        if (collision.collider.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);

        Destroy(gameObject);
    }
}
