using UnityEngine;
using KinematicCharacterController;

[RequireComponent(typeof(PhysicsMover))]
public class MovingPlatformTest : MonoBehaviour, IMoverController
{
    private PhysicsMover _Mover;

    private void Awake()
    {
        _Mover = GetComponent<PhysicsMover>();
        if(_Mover)
            _Mover.MoverController = this;
    }

    public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
    {
        goalPosition = transform.position + (Vector3.forward * 0.01f);
        goalRotation = transform.rotation;
    }
}
