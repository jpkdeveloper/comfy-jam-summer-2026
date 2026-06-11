using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Boulder : Spell
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float knockbackForce = 12f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Shatter;

    private Rigidbody rb;
    private readonly HashSet<Collider> _hit = new();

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
        if (!_hit.Add(collision.collider)) return;

        if (collision.collider.TryGetComponent<IEntity>(out var entity))
            entity.ApplyDamage(0f, transform.forward * knockbackForce, IEntity.DamageType.Range);

        if (collision.collider.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);
    }
}
