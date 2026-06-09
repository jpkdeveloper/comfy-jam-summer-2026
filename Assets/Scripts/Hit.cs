using UnityEngine;



[System.Serializable]
public class Hit
{
    [Header("Damage")]
    public int HealthChange = 0;

    [Header("Status Effects")]
    public StatusEffectTypes StatusEffectTypes;


    public void Apply(IEntity target)
    {
        if (target == null) return;
        
    }
}