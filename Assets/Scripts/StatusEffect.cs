using System;
using UnityEngine;

[Flags]
public enum StatusEffectTypes
{
    None         = 0,
    Chill        = 1 << 0,
    Burn         = 1 << 1,
    Freeze       = 1 << 2,
    Drench       = 1 << 3,
    Poison       = 1 << 4,
    Regeneration = 1 << 5,
    Feather      = 1 << 6,
    Fortified    = 1 << 7,
}

public abstract class StatusEffect
{
    protected readonly IEntity entity;
    private ParticleSystem particles;
    private float elapsed;

    public virtual bool CanRefresh => true;

    public void Refresh() => elapsed = 0f;

    protected StatusEffect(IEntity entity)
    {
        this.entity = entity;
    }

    public abstract StatusEffectTypes Type { get; }
    protected abstract float Duration { get; }
    protected abstract ParticleType Particles { get; }

    public void Apply()
    {
        particles = ParticleTable.Instance.Get(Particles, entity.Transform);
        if (particles != null) particles.Play();
        OnApply();
    }

    public void Remove()
    {
        OnRemove();
        if (particles != null) UnityEngine.Object.Destroy(particles.gameObject);
    }

    protected virtual void OnApply() { }
    protected virtual void OnRemove() { }
    protected virtual void OnTick(float dt) { }

    public bool Tick(float dt)
    {
        elapsed += dt;
        OnTick(dt);
        return elapsed >= Duration;
    }
}

public class Chill : StatusEffect
{
    public Chill(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Chill;
    protected override float Duration => 4f;
    protected override ParticleType Particles => ParticleType.Chill;

    protected override void OnApply()
    {
        if (entity.StatusEffectsHandler.Has(StatusEffectTypes.Burn))
        {
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Burn);
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Chill);
        }

        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Feather);
    }

    protected override void OnRemove() { }
}

public class Burn : StatusEffect
{
    private const float DamageInterval = 0.5f;
    private const float DamagePerTick = 5f;
    private float _damageElapsed;

    public Burn(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Burn;
    protected override float Duration => 4f;
    protected override ParticleType Particles => ParticleType.Burn;

    protected override void OnApply()
    {
        if (entity.StatusEffectsHandler.Has(StatusEffectTypes.Chill))
        {
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Chill);
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Burn);
            return;
        }

        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Freeze);
    }

    protected override void OnTick(float dt)
    {
        _damageElapsed += dt;
        if (_damageElapsed < DamageInterval) return;
        _damageElapsed = 0f;
        entity.ApplyDamage(DamagePerTick, Vector3.zero);
    }

    protected override void OnRemove() { }
}

public class Freeze : StatusEffect
{
    public Freeze(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Freeze;
    public override bool CanRefresh => false;
    protected override float Duration => 6f;
    protected override ParticleType Particles => ParticleType.Freeze;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Chill);
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Feather);
    }

    protected override void OnRemove() { }
}

public class Drench : StatusEffect
{
    public Drench(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Drench;
    protected override float Duration => 5f;
    protected override ParticleType Particles => ParticleType.Drench;

    protected override void OnApply()
    {
        if (entity.StatusEffectsHandler.Has(StatusEffectTypes.Freeze))
        {
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Drench);
            return;
        }

        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Burn);
    }

    protected override void OnRemove() { }
}

public class Poison : StatusEffect
{
    private const float DamageInterval = 1f;
    private const float DamagePerTick = 3f;
    private float _damageElapsed;

    public Poison(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Poison;
    protected override float Duration => 8f;
    protected override ParticleType Particles => ParticleType.Poison;

    protected override void OnApply()
    {
        if (entity.StatusEffectsHandler.Has(StatusEffectTypes.Regeneration))
        {
            entity.StatusEffectsHandler.Remove(StatusEffectTypes.Poison);
        }
    }

    protected override void OnTick(float dt)
    {
        _damageElapsed += dt;
        if (_damageElapsed < DamageInterval) return;
        _damageElapsed = 0f;
        entity.ApplyDamage(DamagePerTick, Vector3.zero);
    }

    protected override void OnRemove() { }
}

public class Regeneration : StatusEffect
{
    private const float HealInterval = 1f;
    private const float HealPerTick = 5f;
    private float _healElapsed;

    public Regeneration(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Regeneration;
    protected override float Duration => 8f;
    protected override ParticleType Particles => ParticleType.Regeneration;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Poison);
    }

    protected override void OnTick(float dt)
    {
        _healElapsed += dt;
        if (_healElapsed < HealInterval) return;
        _healElapsed = 0f;
        entity.ApplyHeal(HealPerTick);
    }

    protected override void OnRemove() { }
}

public class Feather : StatusEffect
{
    private const float SpeedMultiplier = 1.5f;
    private float _originalGravity;

    public Feather(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Feather;
    public override bool CanRefresh => false;
    protected override float Duration => 8f;
    protected override ParticleType Particles => ParticleType.Feather;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Fortified);
        entity.StatusEffectsHandler.AddSpeedMultiplier(SpeedMultiplier);
        _originalGravity = entity.Gravity;
        entity.Gravity = 20f;
    }

    protected override void OnRemove()
    {
        entity.StatusEffectsHandler.RemoveSpeedMultiplier(SpeedMultiplier);
        entity.Gravity = _originalGravity;
    }
}

public class Fortified : StatusEffect
{
    private const float DefenseAmount = 0.5f;
    private const float SpeedMultiplier = 0.6f;

    public Fortified(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Fortified;
    public override bool CanRefresh => false;
    protected override float Duration => 8f;
    protected override ParticleType Particles => ParticleType.Fortified;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Feather);
        entity.StatusEffectsHandler.AddSpeedMultiplier(SpeedMultiplier);
        entity.Defense += DefenseAmount;
    }

    protected override void OnRemove()
    {
        entity.StatusEffectsHandler.RemoveSpeedMultiplier(SpeedMultiplier);
        entity.Defense -= DefenseAmount;
    }
}

