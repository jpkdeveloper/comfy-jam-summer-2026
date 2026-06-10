using UnityEngine;

public class Immolate : Spell
{
    public override void Init(ICaster source)
    {
        source.StatusEffectsManager.Add(new Burn(source));
        Destroy(gameObject);
    }
}
