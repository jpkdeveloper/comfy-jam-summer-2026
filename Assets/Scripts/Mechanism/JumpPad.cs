using UnityEngine;

public class JumpPad : MonoBehaviour
{
    float Impulse = 40.0f;

    [SerializeField]
    private bool _IsActive = false;
    public bool IsActive
    {
        get { return _IsActive; }
        set
        {
            _IsActive = value;
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (!_IsActive)
            return;


        collision.gameObject.TryGetComponent<IPlayer>(out var player);
        player?.ApplyImpulse(transform.up * Impulse);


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
