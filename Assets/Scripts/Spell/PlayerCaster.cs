using UnityEngine;
using UnityEngine.InputSystem;

public interface ICaster
{
    
}

public class PlayerCaster : MonoBehaviour, ICaster
{
    [SerializeField] private Transform castOrigin;
    [SerializeField] private SpellBook spellBook;

    private Spell activeSpell;
    private float _lastCastTime = -Mathf.Infinity;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            TryCast();
    }

    public Spell ActiveSpell => activeSpell;
    public bool HasActiveSpell => activeSpell != null;

    private void TryCast()
    {
        activeSpell = spellBook.SpellGrid.Resolve();
        if (!HasActiveSpell) return;

        Spell instance = Instantiate(activeSpell, castOrigin.position, castOrigin.rotation);
        instance.Init(this);
        _lastCastTime = Time.time;
    }
}
