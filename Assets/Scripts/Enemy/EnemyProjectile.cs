
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyProjectile : MonoBehaviour
{
    private float _speed;
    private float _damage;
    private EntityData _owner;
    private Vector3 _direction;

    public void Initialize(Vector3 direction, EntityData owner, float damage, float speed, float lifetime)
    {
        _direction = direction.normalized;
        _owner = owner;
        _damage = damage;
        _speed = speed;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += _direction * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        EntityData target = other.GetComponentInParent<EntityData>();

        if (target == _owner)
            return;

        if (target != null)
        {
            if (_owner != null && target._isEnemy == _owner._isEnemy)
                return;

            target.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }
}
