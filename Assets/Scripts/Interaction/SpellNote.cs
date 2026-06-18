using UnityEngine;

public class SpellNote : MonoBehaviour, IInteractionHandler
{
    [SerializeField] private Spell spell;
    public Spell Spell => spell;

    public bool IsEnable => true;

    public void OnInteract(IPlayer interactor) { }

    public void OnSelect()
    {
        if (!PlayerController.Instance.IsCrafting)
        {
            PlayerHud.OpenSpellNote(spell);
            PlayerController.Instance.IsReading = true;
        }
    }

    public void OnDeselect()
    {
        PlayerHud.CloseNote();
        PlayerController.Instance.IsReading = false;
    }

    public string GetInteractionOverrideText() => " ";
}
