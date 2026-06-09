using UnityEngine;
using UnityEngine.InputSystem;

public interface ICaster { }

public class PlayerCaster : MonoBehaviour, ICaster
{
    [SerializeField] private Transform castOrigin;
    [SerializeField] private Animator castingHand;
    [SerializeField] private SpellBook spellBook;

    private static readonly int CastHash = Animator.StringToHash("Cast");

    private Spell activeSpell;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            TryCast();
    }

    private void TryCast()
    {
        if (!spellBook.SpellGrid.TryResolve(out activeSpell)) return;

        Spell instance = Instantiate(activeSpell, castOrigin.position, castOrigin.rotation);
        instance.Init(this);
        castingHand.SetTrigger(CastHash);
    }
}
