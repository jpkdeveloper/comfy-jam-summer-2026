using UnityEngine;

public class Zephyr : Spell
{
    public override void Init(ICaster source)
    {
        source.StatusEffectsManager.Add(new Feather(source));
        Destroy(gameObject);
    }
}
