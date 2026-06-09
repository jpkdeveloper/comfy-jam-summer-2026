using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class SpellBook : MonoBehaviour
{
    [field: SerializeField] public SpellGrid SpellGrid { get; private set; }

    private static readonly int OpenHash = Animator.StringToHash("Open");

    private Animator animator;
    private bool closed;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            closed = !closed;
            animator.SetBool(OpenHash, closed);
        }
    }
}
