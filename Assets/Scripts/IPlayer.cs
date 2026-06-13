public interface IPlayer : IEntity<PlayerResources>
{
    public SpellBook SpellBook { get; }

    public void ApplyForce(UnityEngine.Vector3 force);

    public void ApplyImpulse(UnityEngine.Vector3 impulse);

    public void Teleport(UnityEngine.Vector3 worldPosition, UnityEngine.Quaternion faceRotation);

    public void SetMoveState(int newState);
}
