using UnityEngine;

public abstract class Caster : MonoBehaviour
{
    [SerializeField] protected Transform castOrigin;

    public abstract void TryCast();
}

public class PlayerCaster : Caster
{
    [SerializeField] private Animator castingHand;
    [field: SerializeField] public SpellBook SpellBook { get; private set; }

    private static readonly int CastHash = Animator.StringToHash("Cast");

    public override void TryCast()
    {
        castingHand.SetTrigger(CastHash);
        if (!SpellBook.SpellGrid.TryResolve(out var spell)) return;

        Spell instance = Instantiate(spell, castOrigin.position, castOrigin.rotation);
        instance.Init(gameObject);
    }
}
