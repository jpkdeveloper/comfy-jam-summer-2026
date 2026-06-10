using UnityEngine;

public class Fortify : Spell
{
    public override void Init(ICaster source)
    {
        source.StatusEffectsManager.Add(new Fortified(source));
        Destroy(gameObject);
    }
}
