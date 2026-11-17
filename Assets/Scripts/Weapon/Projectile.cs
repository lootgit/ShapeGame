
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _speed = 40f;
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private LayerMask _hitLayers = ~0;

    private float _damage;
    private float _range;
    private float _distanceTravelled;

    private Vector3 _direction;
    private EntityData _owner;

    public void Initialize(float damage, float range, Vector3 direction, EntityData owner)
    {
        _damage = damage;
        _range = range;
        _direction = direction.normalized;
        _owner = owner;

        Destroy(gameObject, _lifeTime);
    }

    private void Update()
    {
        float movement = _speed * Time.deltaTime;

        if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, movement, _hitLayers, QueryTriggerInteraction.Collide))
        {
            EntityData target = hit.collider.GetComponentInParent<EntityData>();

            if (target != null)
            {
                if (target != _owner &&
                    target._isEnemy != _owner._isEnemy)
                {
                    target.TakeDamage(_damage);
                    Destroy(gameObject);
                    return;
                }
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        transform.position += _direction * movement;

        _distanceTravelled += movement;

        if (_distanceTravelled >= _range)
            Destroy(gameObject);
    }
}
