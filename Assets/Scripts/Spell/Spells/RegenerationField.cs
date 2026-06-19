using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class RegenerationField : Spell
{
    [SerializeField] private float groundOffset = 0.05f;
    [SerializeField] private float reapplyInterval = 0.25f;

    private readonly List<IEntity> _entities = new();
    private float _reapplyElapsed;

    public override void Init(GameObject source)
    {
        Vector3 pos = source.transform.position + Vector3.up * groundOffset;
        transform.SetPositionAndRotation(pos, Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<IEntity>(out var entity)) return;
        _entities.Add(entity);
        entity.StatusEffectsHandler.Add(new Regeneration(entity));
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<IEntity>(out var entity)) return;
        _entities.Remove(entity);
    }

    protected override void OnUpdate(float dt)
    {
        _reapplyElapsed += dt;
        if (_reapplyElapsed < reapplyInterval) return;
        _reapplyElapsed = 0f;

        foreach (var entity in _entities)
        {
            if (!entity.StatusEffectsHandler.Has(StatusEffectTypes.Regeneration))
                entity.StatusEffectsHandler.Add(new Regeneration(entity));
        }
    }

    protected override void OnSpellEnd()
    {
        _entities.Clear();

        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            ps.transform.SetParent(null);
            ps.Stop();
            Destroy(ps.gameObject, 1f);
        }
    }
}
