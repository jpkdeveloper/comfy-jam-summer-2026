using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Fireball : Spell
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float forwardOffset = 0.5f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Burn;
    [SerializeField] private Hit hit = new();

    [Header("Particles")]
    [SerializeField] private ParticleSystem trailParticles;
    [SerializeField] private float trailFadeTime = 1f;
    [SerializeField] private ParticleSystem burstParticles;
    [SerializeField] private float burstFadeTime = 2f;

    private Rigidbody _rb;
    private Vector3 _direction;
    private GameObject _source;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public override void Init(GameObject source)
    {
        _source = source;
        _direction = transform.forward;
        _rb.position += _direction * forwardOffset;
    }

    protected override void OnUpdate(float dt)
    {
        _rb.MovePosition(_rb.position + _direction * (speed * dt));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == _source || other.transform.IsChildOf(_source.transform)) return;

        if (other.TryGetComponent<IEntity>(out var entity))
            hit.Apply(entity, _direction);

        if (other.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);

        if (trailParticles != null)
        {
            trailParticles.transform.SetParent(null);
            trailParticles.Stop();
            Destroy(trailParticles.gameObject, trailFadeTime);
        }

        if (burstParticles != null)
        {
            ParticleSystem burst = Instantiate(burstParticles, transform.position, transform.rotation);
            burst.Play();
            Destroy(burst.gameObject, burstFadeTime);
        }

        Destroy(gameObject);
    }
}
