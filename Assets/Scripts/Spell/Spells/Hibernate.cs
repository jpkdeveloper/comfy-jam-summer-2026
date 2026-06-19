using UnityEngine;

public class Hibernate : Spell
{
    [SerializeField] private float manaInterval = 0.25f;
    [SerializeField] private float manaAmount   = 3f;

    private PlayerCaster _caster;
    private float _manaElapsed;

    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Chill(entity));
        source.TryGetComponent(out _caster);
    }

    protected override void OnUpdate(float dt)
    {
        if (_caster == null) return;
        _manaElapsed += dt;
        if (_manaElapsed < manaInterval) return;
        _manaElapsed -= manaInterval;
        _caster.RestoreMana(manaAmount);
    }
}
