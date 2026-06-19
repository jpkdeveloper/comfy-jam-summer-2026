using UnityEngine;

public interface IEntity
{
    public Transform Transform { get; }
    public StatusEffectHandler StatusEffectsHandler { get; }
    public float Gravity { get; set; }
    public float Defense { get; set; }
    public void ApplyDamage(int damage, Vector3 knockbackVelocity);
    public void ApplyHeal(int amount);
}

public interface IEntity<TResource> : IEntity where TResource : EntityHealth
{
    public TResource Resource { get; }
}
