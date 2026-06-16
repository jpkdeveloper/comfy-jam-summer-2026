using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private Hit hit = new();
    [SerializeField] private float interval = 0.5f;

    private readonly List<IEntity> _entities = new();
    private readonly Dictionary<IEntity, float> _nextHitTime = new();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<IEntity>(out var entity)) return;
        _entities.Add(entity);
        if (!_nextHitTime.ContainsKey(entity))
            _nextHitTime[entity] = 0f;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<IEntity>(out var entity))
            _entities.Remove(entity);
    }

    private void Update()
    {
        foreach (var entity in _entities)
        {
            if (Time.time < _nextHitTime[entity]) continue;
            _nextHitTime[entity] = Time.time + interval;
            Vector3 dir = (entity.Transform.position - transform.position).normalized;
            hit.Apply(entity, dir);
        }
    }

    private void OnDisable()
    {
        _entities.Clear();
        _nextHitTime.Clear();
    }
}
