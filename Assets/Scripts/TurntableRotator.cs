using UnityEngine;

public class TurntableRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 45f;
    [SerializeField] private Space rotationSpace = Space.Self;
    [SerializeField] private float hoverHeight = 0.25f;
    [SerializeField] private float hoverSpeed = 2f;

    private Vector3 startLocalPosition;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, rotationSpace);

        float hoverOffset = Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
        transform.localPosition = startLocalPosition + new Vector3(0f, hoverOffset, 0f);
    }
}