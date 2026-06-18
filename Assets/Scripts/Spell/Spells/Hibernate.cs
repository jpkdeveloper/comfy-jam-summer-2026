using UnityEngine;

public class Hibernate : Spell
{
    public override void Init(GameObject source)
    {
        if (!source.TryGetComponent<IEntity>(out var entity)) return;
        entity.StatusEffectsHandler.Add(new Chill(entity));
        Destroy(gameObject);
    }
}
