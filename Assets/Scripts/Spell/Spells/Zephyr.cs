using UnityEngine;

public class Zephyr : Spell
{
    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Feather(entity));
        Destroy(gameObject);
    }
}
