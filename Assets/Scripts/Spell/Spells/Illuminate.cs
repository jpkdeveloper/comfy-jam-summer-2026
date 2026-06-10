using UnityEngine;

[RequireComponent(typeof(Light))]
public class Illuminate : Spell
{
    public override void Init(ICaster source)
    {
        transform.SetParent(source.Transform);
        transform.localPosition = Vector3.zero;
    }
}
