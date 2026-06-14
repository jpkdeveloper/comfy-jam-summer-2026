using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private bool scaleToFitFarPlane = true;
    [SerializeField] [Range(0.01f, 1f)] private float farPlaneMargin = 0.95f;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        transform.position = targetCamera.transform.position;

        if (scaleToFitFarPlane)
        {
            float diameter = targetCamera.farClipPlane * farPlaneMargin * 2f;
            transform.localScale = Vector3.one * diameter;
        }
    }
}
