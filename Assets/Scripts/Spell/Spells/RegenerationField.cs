using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class RegenerationField : Spell
{
    [SerializeField] private float healPerTick = 1f;
    [SerializeField] private float healInterval = 1f;
    [SerializeField] private float groundOffset = 0.05f;

    private readonly List<IEntity> _entities = new();
    private readonly Dictionary<IEntity, float> _nextHealTime = new();

    public override void Init(GameObject source)
    {
        Vector3 pos = source.transform.position + Vector3.up * groundOffset;
        transform.SetPositionAndRotation(pos, Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<IEntity>(out var entity)) return;
        _entities.Add(entity);
        if (!_nextHealTime.ContainsKey(entity))
            _nextHealTime[entity] = 0f;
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
            if (Time.time < _nextHealTime[entity]) continue;
            _nextHealTime[entity] = Time.time + healInterval;
            entity.ApplyHeal(healPerTick);
        }
    }

    protected override void OnSpellEnd()
    {
        _entities.Clear();
        _nextHealTime.Clear();

        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.transform.SetParent(null);
            ps.Stop();
            Destroy(ps.gameObject, 1f);
        }
    }
}
