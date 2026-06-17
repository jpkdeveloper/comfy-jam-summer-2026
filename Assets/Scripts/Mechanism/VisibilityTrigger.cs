using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Renderer))]
public class VisibilityTrigger : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float requiredTime = 0f;
    [SerializeField] private UnityEvent onActivate;
    [SerializeField] private UnityEvent onDeactivate;

    private Renderer _renderer;
    private Plane[] _planes;
    private bool _isActive;
    private float _elapsed;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (targetCamera == null) targetCamera = Camera.main;
    }

    private void Update()
    {
        _planes = GeometryUtility.CalculateFrustumPlanes(targetCamera);
        bool visible = GeometryUtility.TestPlanesAABB(_planes, _renderer.bounds);

        if (!visible)
        {
            _elapsed = 0f;
            if (_isActive) { _isActive = false; onDeactivate.Invoke(); }
            return;
        }

        if (_isActive) return;

        _elapsed += Time.deltaTime;
        if (_elapsed < requiredTime) return;

        _isActive = true;
        onActivate.Invoke();
    }
}
