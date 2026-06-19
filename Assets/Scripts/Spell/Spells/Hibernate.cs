using UnityEngine;

public class Hibernate : Spell
{
    [SerializeField] private float manaInterval = 0.25f;
    [SerializeField] private float manaAmount   = 3f;

    private PlayerCaster _caster;
    private float _elapsed;

    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Chill(entity));
        source.TryGetComponent(out _caster);
    }

    protected override void OnUpdate(float dt)
    {
        if (_caster == null) return;
        _elapsed += dt;
        if (_elapsed < manaInterval) return;
        _elapsed -= manaInterval;
        _caster.UseMana(-manaAmount);
    }
}
