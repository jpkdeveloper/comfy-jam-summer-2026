using UnityEngine;

public class TeleportSpell : Spell
{
    public override void Init(GameObject source)
    {
        Transform destination = LevelManager.Instance.TeleportDestination;
        if (destination == null) return;

        if (source.TryGetComponent<PlayerController>(out var player))
            player.Teleport(destination.position, destination.rotation);

        Destroy(gameObject);
    }
}
