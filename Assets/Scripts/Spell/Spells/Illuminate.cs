using UnityEngine;

[RequireComponent(typeof(Light))]
public class Illuminate : Spell
{
    public override void Init(GameObject source)
    {
        transform.SetParent(source.transform);
        transform.localPosition = Vector3.zero;
    }
}
