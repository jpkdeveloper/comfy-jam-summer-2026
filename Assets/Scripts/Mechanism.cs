using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class Mechanism : MonoBehaviour
{
    [field: SerializeField] public bool IsActive { get; private set; }

    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;

    private Animator _animator;
    private static readonly int ActiveHash = Animator.StringToHash("Activate");

    public AudioClip ActivateSound;
    public AudioClip DeactivateSound;
    [SerializeField] private float audioDistance = 20f;


    private void Awake()
    {
        _animator = GetComponent<Animator>();
        SetState(IsActive);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        SetState(IsActive);
    }

    public void Activate()   => SetState(true);
    public void Deactivate() => SetState(false);

    private void SetState(bool active)
    {
        IsActive = active;
        if (_animator != null && _animator.runtimeAnimatorController != null)
            _animator.SetBool(ActiveHash, active);

        if (active)
        {
            onActivate.Invoke();
            AudioManager.PlayAudio(ActivateSound, transform.position, audioDistance);
        }
        else
        {
            onDeactivate.Invoke();
            AudioManager.PlayAudio(DeactivateSound, transform.position, audioDistance);
        }
    }

    public void PlaySound(AudioClip audio)
    {
        AudioManager.PlayAudio(audio, transform.position, audioDistance);
    }
}
