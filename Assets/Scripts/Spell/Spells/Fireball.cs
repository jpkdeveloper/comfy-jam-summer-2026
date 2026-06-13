using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Fireball : Spell
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Burn;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void Init(GameObject source)
    {
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent<IEntity>(out var entity))
            entity.StatusEffectsHandler.Add(new Burn(entity));

        if (collision.collider.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);

        Destroy(gameObject);
    }
}
