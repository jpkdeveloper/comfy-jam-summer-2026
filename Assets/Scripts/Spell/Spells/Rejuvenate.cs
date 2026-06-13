using UnityEngine;

public class Rejuvenate : Spell
{
    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Regeneration(entity));
        Destroy(gameObject);
    }
}
