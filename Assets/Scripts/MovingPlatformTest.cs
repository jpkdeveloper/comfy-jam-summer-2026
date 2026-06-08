using UnityEngine;
using KinematicCharacterController;
using UnityEngine.Playables;

[RequireComponent(typeof(PhysicsMover))]
[RequireComponent(typeof(PlayableDirector))]
[RequireComponent(typeof(Animator))]
public class MovingPlatformTest : MonoBehaviour, IMoverController
{
    [SerializeField]
    private PhysicsMover _Mover;

    [SerializeField]
    private PlayableDirector _Director;

    private void Awake()
    {
        _Mover = GetComponent<PhysicsMover>();
        _Mover.MoverController = this;

        _Director = GetComponent<PlayableDirector>();
    }

    public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
    {
        Transform startingTransform = transform;

        EvaluateAtTime(Time.time);

        goalPosition = transform.position;
        goalRotation = transform.rotation;

        transform.position = startingTransform.position;
        transform.rotation = startingTransform.rotation;
    }

    public void EvaluateAtTime(double time)
    {
        _Director.time = time % _Director.duration;
        _Director.Evaluate();
    }
}
