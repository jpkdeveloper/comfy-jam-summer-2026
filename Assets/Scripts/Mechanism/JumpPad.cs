using UnityEngine;

public class JumpPad : MonoBehaviour
{
    public AudioClip Audio;
    [SerializeField] private float audioDistance = 20f;
    public float Impulse = 40.0f;
    public bool DestroyOnUse = false;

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
        AudioManager.PlayAudio(Audio, transform.position, audioDistance);

        if(DestroyOnUse)
        Destroy(gameObject);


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
