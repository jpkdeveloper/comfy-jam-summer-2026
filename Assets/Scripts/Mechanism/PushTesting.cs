using UnityEngine;

public class PushTesting : MonoBehaviour
{
    private IPlayer controller;

    public float pushForce = 10.0f;

    // Update is called once per frame
    void Update()
    {
        controller?.ApplyForce(transform.forward * -1.0f * pushForce);
        controller?.SetMoveState((int)PlayerController.MoveState.Floating);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.TryGetComponent(out controller))
        {
            controller.SetMoveState((int)PlayerController.MoveState.Floating);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var player = other.gameObject.GetComponent<IPlayer>();
        if (player == controller)
        {
            controller.SetMoveState((int)PlayerController.MoveState.None);
            controller = null;
        }
    }


}
