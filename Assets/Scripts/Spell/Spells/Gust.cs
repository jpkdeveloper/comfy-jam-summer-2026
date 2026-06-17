using UnityEngine;

public class Gust : Spell
{
    [SerializeField] private float radius = 3f;
    [SerializeField] private float knockbackForce = 15f;
    [SerializeField] private float rigidbodyForce = 10f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Force | TriggerFlags.Douse;
    [SerializeField] private LayerMask affectedLayers;

    [Header("Particles")]
    [SerializeField] private ParticleSystem burstParticles;
    [SerializeField] private float burstFadeTime = 1f;

    private static readonly Collider[] Buffer = new Collider[32];

    public override void Init(GameObject source)
    {
        Vector3 direction = transform.forward;

        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, Buffer, affectedLayers);
        for (int i = 0; i < count; i++)
        {
            if (Buffer[i].TryGetComponent<IEntity>(out var entity))
                entity.ApplyDamage(0f, direction * knockbackForce);

            if (Buffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(catalystFlags);

            if (Buffer[i].attachedRigidbody != null && !Buffer[i].attachedRigidbody.isKinematic)
                Buffer[i].attachedRigidbody.AddForce(direction * rigidbodyForce, ForceMode.Impulse);
        }

        if (burstParticles != null)
        {
            ParticleSystem burst = Instantiate(burstParticles, transform.position, transform.rotation);
            burst.Play();
            Destroy(burst.gameObject, burstFadeTime);
        }

        Destroy(gameObject);
    }

    protected override void OnUpdate(float dt) { }
}
