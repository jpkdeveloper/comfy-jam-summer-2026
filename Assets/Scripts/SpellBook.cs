using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class SpellBook : MonoBehaviour
{
    [SerializeField] private Element unlockedElements;

    public bool HasElement(Element element) => (unlockedElements & element) != 0;
    public void UnlockElement(Element element) => unlockedElements |= element;

    [field: SerializeField] public SpellGrid SpellGrid { get; private set; }

    private static readonly int OpenHash = Animator.StringToHash("Open");

    private Animator animator;
    private bool closed;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        closed = false;
        animator.SetBool(OpenHash, closed);
    }

    public void ToggleOpen()
    {
        closed = !closed;
        animator.SetBool(OpenHash, closed);
    }

    public void SetOpen(bool open)
    {
        closed = open;
        animator.SetBool(OpenHash, closed);
    }
}
