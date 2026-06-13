using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FreezingPuddle : MonoBehaviour
{
    [SerializeField] private float duration = 6f;

    private float _elapsed;

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (_elapsed >= duration)
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IEntity>(out var entity))
            entity.StatusEffectsHandler.Add(new Freeze(entity));
    }
}
