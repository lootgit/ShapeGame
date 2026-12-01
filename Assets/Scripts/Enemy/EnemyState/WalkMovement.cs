
using UnityEngine;

public class WalkMovement : EnemyMovement
{
    [Header("References")]
    [SerializeField] protected Rigidbody _rb;
    [SerializeField] protected EntityData _entityData;

    [Header("Movement")]
    [SerializeField] protected float _rotationSpeed = 10f;

    protected virtual void Awake()
    {
        if (_rb == null)
            _rb = GetComponent<Rigidbody>();

        if (_entityData == null)
            _entityData = GetComponent<EntityData>();
    }

    public override void MoveToTarget(Transform target)
    {
        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        Vector3 velocity = direction * _entityData._moveSpeed._totalValue;

        _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);

        RotateTowards(direction);
    }

    protected void RotateTowards(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    public override void StopMovement()
    {
        _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
    }
}
