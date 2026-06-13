using UnityEngine;

public class Fortify : Spell
{
    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Fortified(entity));
        Destroy(gameObject);
    }
}
