using UnityEngine;

public class PushTesting : MonoBehaviour
{
    private PlayerController controller;

    public float pushForce = 10.0f;

    // Update is called once per frame
    void Update()
    {
        if(controller)
        {
            controller.ApplyForce(transform.forward * -1.0f * pushForce);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.TryGetComponent(out controller))
        {
            controller.SetMoveState(PlayerController.MoveState.Floating);
        }
    }

    private void OnTriggerExit(Collider other)
    { 
        if(other.gameObject == controller.gameObject)
        {
            controller.SetMoveState(PlayerController.MoveState.None);
            controller = null;
        }
    }
}
