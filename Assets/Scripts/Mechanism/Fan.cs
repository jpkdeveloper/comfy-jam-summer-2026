using UnityEngine;

public class Fan : MonoBehaviour
{
    [SerializeField]
    private Animator _FanAnimator;

    [SerializeField]
    private ParticleSystem _WindParticle;

    private IPlayer _TargetPlayer;

    [SerializeField]
    private bool _IsActive = false;
    public bool IsActive
    {
        get { return _IsActive; }
        set 
        { 
            _IsActive = value;
            _FanAnimator.SetBool("IsSpinning", _IsActive);

            if(_IsActive)
            {
                _WindParticle.Play();
                return;
            }

            _WindParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    public float PushForce = 10.0f;

    private void Start()
    {
        IsActive = IsActive;
    }

    private void FixedUpdate()
    {
        if(_TargetPlayer != null && IsActive)
        {
            _TargetPlayer?.ApplyForce(transform.up * PushForce);
            _TargetPlayer?.SetMoveState((int)PlayerController.MoveState.Floating);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        collision.gameObject.TryGetComponent(out _TargetPlayer);
    }

    private void OnTriggerExit(Collider other)
    {
        // There really won't be a case there there is another IPlayer
        // but just in case
        if (other.gameObject.GetComponent<IPlayer>() == _TargetPlayer)
        {
            _TargetPlayer.SetMoveState((int)PlayerController.MoveState.None);
            _TargetPlayer = null;
        }
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
