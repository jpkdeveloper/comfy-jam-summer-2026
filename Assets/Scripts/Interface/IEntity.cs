using UnityEngine;

public interface IEntity
{
    public Transform Transform { get; }
    public StatusEffectHandler StatusEffectsHandler { get; }
    public float Gravity { get; set; }
    public float Defense { get; set; }
    public void ApplyDamage(float damage, Vector3 knockbackVelocity);
    public void ApplyHeal(float amount);
}

public interface IEntity<TResource> : IEntity where TResource : EntityResources
{
    public TResource Resource { get; }
}
