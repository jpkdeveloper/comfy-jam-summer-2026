using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Mechanism : MonoBehaviour
{
    [field: SerializeField] public bool IsActive { get; private set; }

    private Animator _animator;
    private static readonly int ActiveHash = Animator.StringToHash("Activate");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _animator.SetBool(ActiveHash, IsActive);
    }

    public void Activate()   => SetState(true);
    public void Deactivate() => SetState(false);

    private void SetState(bool active)
    {
        IsActive = active;
        _animator.SetBool(ActiveHash, active);
    }
}
