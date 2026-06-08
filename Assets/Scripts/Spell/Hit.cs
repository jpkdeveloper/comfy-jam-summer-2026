using UnityEngine;

public interface IStatusEffects
{
    void ApplySlow(float slowAmount);
    void ApplyBurn(int burnAmount);
}

public interface IDamageable
{
    public void TakeDamage(int damage);
    public void Heal(int healAmount);
}


[System.Serializable]
public class Hit
{
    [Header("Damage")]
    public int Damage = 10;

    [Header("Status Effects")]
    public float SlowAmount = 0f;
    public int BurnAmount = 0;


    public void Apply(IEntity target)
    {
        if (target == null) return;
        
    }
}