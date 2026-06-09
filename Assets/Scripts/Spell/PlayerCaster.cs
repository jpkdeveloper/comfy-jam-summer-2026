using UnityEngine;

public interface ICaster { }

public class PlayerCaster : MonoBehaviour, ICaster
{
    [SerializeField] private Transform castOrigin;
    [SerializeField] private Animator castingHand;
    [field: SerializeField] public SpellBook SpellBook { get; private set; }

    private static readonly int CastHash = Animator.StringToHash("Cast");

    private Spell activeSpell;

    public void TryCast()
    {
        castingHand.SetTrigger(CastHash);
        if (!SpellBook.SpellGrid.TryResolve(out activeSpell)) return;

        Spell instance = Instantiate(activeSpell, castOrigin.position, castOrigin.rotation);
        instance.Init(this);
    }
}
