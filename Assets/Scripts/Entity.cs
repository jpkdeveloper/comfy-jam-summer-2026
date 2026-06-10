using UnityEngine;

public interface IEntity
{
    public Transform Transform { get; }

    enum DamageType
    {
        None = 0,
        Range = 1,
        Melee = 2
    }

    public StatusEffectManager StatusEffectsManager { get; }

    public float Gravity { get; set; }
    public float Defense { get; set; }
    public void ApplyDamage(float damage, Vector3 knockbackVelocity, DamageType damageType = DamageType.None);
    public void Heal(float amount);
}
