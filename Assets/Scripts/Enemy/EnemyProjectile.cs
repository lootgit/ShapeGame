
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private float _speed;
    private float _damage;
    private EntityData _owner;
    private Vector3 _direction;
    private bool _hasHit;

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
        if (_hasHit)
            return;

        transform.position += _direction * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit)
            return;

        EntityData target = other.GetComponentInParent<EntityData>();

        if (target == _owner)
            return;

        if (target != null)
        {
            if (_owner != null && target._isEnemy == _owner._isEnemy)
                return;

            _hasHit = true;
            target.TakeDamage(_damage);
            Destroy(gameObject);
        }
        else
        {
            _hasHit = true;
            Destroy(gameObject);
        }
    }
}
