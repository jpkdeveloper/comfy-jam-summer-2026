using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Rain : Spell
{
    [SerializeField] private float castDistance = 1f;
    [SerializeField] private float drenchInterval = 0.5f;
    [SerializeField] private TriggerFlags catalystFlags = TriggerFlags.Drench | TriggerFlags.Grow;
    [SerializeField] private LayerMask obstacleMask;

    private readonly List<IEntity> _entities = new();
    private readonly Dictionary<IEntity, float> _nextHitTime = new();

    public override void Init(GameObject source)
    {
        Vector3 origin  = transform.position;
        Vector3 forward = transform.forward;

        Vector3 pos = Physics.Raycast(origin, forward, out RaycastHit hit, castDistance, obstacleMask)
            ? hit.point
            : origin + forward * castDistance;

        transform.SetPositionAndRotation(pos, Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IEntity>(out var entity))
        {
            _entities.Add(entity);
            if (!_nextHitTime.ContainsKey(entity))
                _nextHitTime[entity] = 0f;
        }

        if (other.TryGetComponent<Triggerable>(out var triggerable))
            triggerable.TryTrigger(catalystFlags);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<IEntity>(out var entity))
            _entities.Remove(entity);
    }

    protected override void OnUpdate(float dt)
    {
        foreach (var entity in _entities)
        {
            if (Time.time < _nextHitTime[entity]) continue;
            _nextHitTime[entity] = Time.time + drenchInterval;
            entity.StatusEffectsHandler.Add(new Drench(entity));
        }
    }

    protected override void OnSpellEnd()
    {
        _entities.Clear();
        _nextHitTime.Clear();

        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.transform.SetParent(null);
            ps.Stop();
            Destroy(ps.gameObject, 1f);
        }
    }
}
