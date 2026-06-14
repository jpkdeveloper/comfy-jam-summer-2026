using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Lever : InteractiveTriggerable
{
    public Animator Animator;

    public bool IsOn = false;

    private void Awake()
    {
        Animator = GetComponent<Animator>();
    }

    public override void OnInteract(IPlayer interactor)
    {
        IsOn = !IsOn;
        Animator.SetBool("IsOn", IsOn);

        if (IsOn)
        {
            Activate();
            return;
        }
        Deactivate();
    }
}
