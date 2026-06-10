using UnityEngine;

public interface ICaster : IEntity { }

public class PlayerCaster : MonoBehaviour
{
    [SerializeField] private Transform castOrigin;
    [SerializeField] private Animator castingHand;
    [field: SerializeField] public SpellBook SpellBook { get; private set; }

    private static readonly int CastHash = Animator.StringToHash("Cast");

    private Spell activeSpell;

    public void TryCast(ICaster caster)
    {
        castingHand.SetTrigger(CastHash);
        if (!SpellBook.SpellGrid.TryResolve(out activeSpell)) return;

        Spell instance = Instantiate(activeSpell, castOrigin.position, castOrigin.rotation);
        instance.Init(caster);
    }
}
