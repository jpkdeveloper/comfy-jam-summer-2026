using UnityEngine;

[System.Serializable]
public class Hit
{
    [Header("Damage")]
    public int HealthChange = 0;
    public float KnockbackForce = 0f;

    [Header("Status Effects")]
    public StatusEffectTypes statusEffects;

    public void Apply(IEntity target, Vector3 direction)
    {
        if (target == null) return;

        if (HealthChange != 0)
            target.ApplyDamage(HealthChange, direction * KnockbackForce);

        if (statusEffects == StatusEffectTypes.None) return;

        var handler = target.StatusEffectsHandler;
        if ((statusEffects & StatusEffectTypes.Chill)        != 0) handler.Add(new Chill(target));
        if ((statusEffects & StatusEffectTypes.Burn)         != 0) handler.Add(new Burn(target));
        if ((statusEffects & StatusEffectTypes.Drench)       != 0) handler.Add(new Drench(target));
        if ((statusEffects & StatusEffectTypes.Poison)       != 0) handler.Add(new Poison(target));
        if ((statusEffects & StatusEffectTypes.Regeneration) != 0) handler.Add(new Regeneration(target));
        if ((statusEffects & StatusEffectTypes.Feather)      != 0) handler.Add(new Feather(target));
        if ((statusEffects & StatusEffectTypes.Fortified)    != 0) handler.Add(new Fortified(target));
    }
}
