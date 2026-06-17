using UnityEngine;

public class Bounce : Spell
{
    [SerializeField] private float range = 3f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private ParticleSystem particles;

    public override void Init(GameObject source)
    {
        Vector3 origin  = transform.position;
        Vector3 forward = transform.forward;

        Vector3 pos = Physics.Raycast(origin, forward, out RaycastHit hit, range, obstacleMask)
            ? hit.point
            : origin + forward * range;

        transform.SetPositionAndRotation(pos, Quaternion.identity);

        if (particles != null)
        {
            particles.transform.SetParent(null);
            Destroy(particles.gameObject, Duration);
        }
    }
}
