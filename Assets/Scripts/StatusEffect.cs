using System;
using UnityEngine;

[Flags]
public enum StatusEffectTypes
{
    None         = 0,
    Chill        = 1 << 0,
    Burn         = 1 << 1,
    Drench       = 1 << 2,
    Poison       = 1 << 3,
    Regeneration = 1 << 4,
    Feather      = 1 << 5,
    Fortified    = 1 << 6,
}

public abstract class StatusEffect
{
    protected readonly IEntity entity;
    private ParticleSystem particles;
    private float elapsed;

    public virtual bool CanRefresh => true;

    public virtual bool ShouldCancel(StatusEffectHandler handler) => false;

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

    public void Remove(bool instant = false)
    {
        OnRemove();
        if (particles == null) return;
        particles.Stop();
        UnityEngine.Object.Destroy(particles.gameObject, instant ? 0f : 1f);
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
    private const float SpeedMultiplier = 0.2f;
    private const float JumpMultiplier  = 0.5f;

    public Chill(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Chill;
    protected override float Duration => 10f;
    protected override ParticleType Particles => ParticleType.Chill;

    public override bool ShouldCancel(StatusEffectHandler handler)
    {
        if (!handler.Has(StatusEffectTypes.Burn)) return false;
        handler.Remove(StatusEffectTypes.Burn);
        return true;
    }

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Feather);
        entity.StatusEffectsHandler.AddSpeedMultiplier(SpeedMultiplier);
        entity.StatusEffectsHandler.AddJumpMultiplier(JumpMultiplier);
    }

    protected override void OnRemove()
    {
        entity.StatusEffectsHandler.RemoveSpeedMultiplier(SpeedMultiplier);
        entity.StatusEffectsHandler.RemoveJumpMultiplier(JumpMultiplier);
    }
}

public class Burn : StatusEffect
{
    private const float DamageInterval = 2.5f;
    private const int DamagePerTick = 1;
    private const int NumTicks = 4;
    private const float IgniteRadius = 3f;
    private const float IgniteInterval = 0.1f;
    private static readonly Collider[] OverlapBuffer = new Collider[16];
    private float _damageElapsed;
    private float _igniteElapsed;

    public Burn(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Burn;
    protected override float Duration => DamageInterval * NumTicks;
    protected override ParticleType Particles => ParticleType.Burn;

    public override bool ShouldCancel(StatusEffectHandler handler)
    {
        if (!handler.Has(StatusEffectTypes.Chill)) return false;
        handler.Remove(StatusEffectTypes.Chill);
        return true;
    }

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Drench);
        if (entity.Transform.TryGetComponent<TriggerSource>(out var src))
            src.flags |= TriggerFlags.Burn;
    }

    protected override void OnTick(float dt)
    {
        _damageElapsed += dt;
        if (_damageElapsed >= DamageInterval)
        {
            _damageElapsed -= DamageInterval;
            entity.ApplyDamage(DamagePerTick, Vector3.zero);
        }

        _igniteElapsed += dt;
        if (_igniteElapsed < IgniteInterval) return;
        _igniteElapsed -= IgniteInterval;

        int count = Physics.OverlapSphereNonAlloc(entity.Transform.position, IgniteRadius, OverlapBuffer);
        for (int i = 0; i < count; i++)
        {
            if (OverlapBuffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(TriggerFlags.Burn);
        }
    }

    protected override void OnRemove()
    {
        if (entity.Transform.TryGetComponent<TriggerSource>(out var src))
            src.flags &= ~TriggerFlags.Burn;
    }
}

public class Drench : StatusEffect
{
    private const float DouseRadius = 3f;
    private const float DouseInterval = 0.1f;
    private static readonly Collider[] OverlapBuffer = new Collider[16];
    private float _douseElapsed;

    public Drench(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Drench;
    protected override float Duration => 5f;
    protected override ParticleType Particles => ParticleType.Drench;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Burn);
        if (entity.Transform.TryGetComponent<TriggerSource>(out var src))
            src.flags |= TriggerFlags.Drench;
    }

    protected override void OnTick(float dt)
    {
        _douseElapsed += dt;
        if (_douseElapsed < DouseInterval) return;
        _douseElapsed -= DouseInterval;

        int count = Physics.OverlapSphereNonAlloc(entity.Transform.position, DouseRadius, OverlapBuffer);
        for (int i = 0; i < count; i++)
        {
            if (OverlapBuffer[i].TryGetComponent<Triggerable>(out var triggerable))
                triggerable.TryTrigger(TriggerFlags.Douse);
        }
    }

    protected override void OnRemove()
    {
        if (entity.Transform.TryGetComponent<TriggerSource>(out var src))
            src.flags &= ~TriggerFlags.Drench;
    }
}

public class Poison : StatusEffect
{
    private const float DamageInterval = 1f;
    private const int DamagePerTick = 3;
    private const int NumTicks = 8;
    private float _damageElapsed;

    public Poison(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Poison;
    protected override float Duration => DamageInterval * NumTicks;
    protected override ParticleType Particles => ParticleType.Poison;

    public override bool ShouldCancel(StatusEffectHandler handler) =>
        handler.Has(StatusEffectTypes.Regeneration);

    protected override void OnTick(float dt)
    {
        _damageElapsed += dt;
        if (_damageElapsed < DamageInterval) return;
        _damageElapsed -= DamageInterval;
        entity.ApplyDamage(DamagePerTick, Vector3.zero);
    }

    protected override void OnRemove() { }
}

public class Regeneration : StatusEffect
{
    private const float HealInterval = 3f;
    private const float HealPerTick = 1f;
    private const int NumTicks = 10;
    private float _healElapsed;

    public Regeneration(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Regeneration;
    protected override float Duration => HealInterval * NumTicks;
    protected override ParticleType Particles => ParticleType.Regeneration;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Poison);
    }

    protected override void OnTick(float dt)
    {
        _healElapsed += dt;
        if (_healElapsed < HealInterval) return;
        _healElapsed -= HealInterval;
        entity.ApplyHeal(HealPerTick);
    }

    protected override void OnRemove() { }
}

public class Feather : StatusEffect
{
    private const float SpeedMultiplier = 1.15f;
    private const float GravityMultiplier = 1.3f;
    private float _originalGravity;

    public Feather(IEntity entity) : base(entity) { }

    public override StatusEffectTypes Type => StatusEffectTypes.Feather;
    public override bool CanRefresh => false;
    protected override float Duration => 20f;
    protected override ParticleType Particles => ParticleType.Feather;

    protected override void OnApply()
    {
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Fortified);
        entity.StatusEffectsHandler.Remove(StatusEffectTypes.Chill);
        entity.StatusEffectsHandler.AddSpeedMultiplier(SpeedMultiplier);
        _originalGravity = entity.Gravity;
        entity.Gravity *= GravityMultiplier;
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

