using UnityEngine;

public class Rejuvenate : Spell
{
    public override void Init(ICaster source)
    {
        source.StatusEffectsManager.Add(new Regeneration(source));
        Destroy(gameObject);
    }
}
