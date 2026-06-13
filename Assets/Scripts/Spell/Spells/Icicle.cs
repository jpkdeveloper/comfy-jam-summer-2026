using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Icicle : Spell
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Freeze;
    [SerializeField] private FreezingPuddle puddlePrefab;
    [SerializeField] private LayerMask waterMask;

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
            entity.StatusEffectsHandler.Add(new Freeze(entity));

        if (collision.collider.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);

        if (puddlePrefab != null && ((1 << collision.collider.gameObject.layer) & waterMask) != 0)
        {
            ContactPoint contact = collision.GetContact(0);
            Instantiate(puddlePrefab, contact.point, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
