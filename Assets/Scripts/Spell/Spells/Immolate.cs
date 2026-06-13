using UnityEngine;

public class Immolate : Spell
{
    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Burn(entity));
        Destroy(gameObject);
    }
}
