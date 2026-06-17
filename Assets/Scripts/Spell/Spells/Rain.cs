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
    private readonly Dictionary<IEntity, float> _nextEntityTime = new();
    private readonly List<Triggerable> _triggerables = new();
    private readonly Dictionary<Triggerable, float> _nextTriggerTime = new();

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
            if (!_nextEntityTime.ContainsKey(entity))
                _nextEntityTime[entity] = 0f;
        }

        if (other.TryGetComponent<Triggerable>(out var triggerable))
        {
            _triggerables.Add(triggerable);
            if (!_nextTriggerTime.ContainsKey(triggerable))
                _nextTriggerTime[triggerable] = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<IEntity>(out var entity))
            _entities.Remove(entity);

        if (other.TryGetComponent<Triggerable>(out var triggerable))
            _triggerables.Remove(triggerable);
    }

    protected override void OnUpdate(float dt)
    {
        foreach (var entity in _entities)
        {
            if (Time.time < _nextEntityTime[entity]) continue;
            _nextEntityTime[entity] = Time.time + drenchInterval;
            entity.StatusEffectsHandler.Add(new Drench(entity));
        }

        foreach (var triggerable in _triggerables)
        {
            if (Time.time < _nextTriggerTime[triggerable]) continue;
            _nextTriggerTime[triggerable] = Time.time + drenchInterval;
            triggerable.TryTrigger(catalystFlags);
        }
    }

    protected override void OnSpellEnd()
    {
        _entities.Clear();
        _nextEntityTime.Clear();
        _triggerables.Clear();
        _nextTriggerTime.Clear();

        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.transform.SetParent(null);
            ps.Stop();
            Destroy(ps.gameObject, 1f);
        }
    }
}
