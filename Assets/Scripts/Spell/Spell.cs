using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Spell : MonoBehaviour
{
    [Header("Identity")]
    [field: SerializeField] public string SpellName { get; private set; }
    [field: SerializeField] [TextArea] public string Description { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Attributes")]
    [field: SerializeField] public float Duration { get; private set; }

    [Header("Offset")]
    [field: SerializeField] public Vector3 LocalOffset { get; private set; }

    [Header("Movement")]
    [field: SerializeField] public float Speed { get; private set; }

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();       
    }

    public void Init(ICaster source)
    {
        transform.position = transform.TransformPoint(LocalOffset);
    }


    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Speed * Time.fixedDeltaTime * transform.forward);
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent<IEntity>(out var targetEntity)) return;
    }
}

