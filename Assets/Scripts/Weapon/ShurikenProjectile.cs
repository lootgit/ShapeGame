
using UnityEngine;

public class ShurikenProjectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _outboundSpeed = 20f;
    [SerializeField] private float _returnSpeed = 25f;
    [SerializeField] private float _lingerDuration = 1f;
    [SerializeField] private float _returnDistance = 0.5f;

    [Header("Damage")]
    [SerializeField] private bool _damageOnReturn = false;

    private Transform _barrelPoint;
    private Vector3 _direction;
    private float _damage;
    private float _range;
    private float _distanceTravelled;
    private float _lingerTimer;

    private bool _returning;
    private bool _initialized;

    public void Initialize(float damage, float range, Vector3 direction, Transform barrelPoint)
    {
        _damage = damage;
        _range = range;
        _direction = direction.normalized;
        _barrelPoint = barrelPoint;
        _initialized = true;
    }

    private void Update()
    {
        if (!_initialized || _barrelPoint == null)
        {
            Destroy(gameObject);
            return;
        }

        if (!_returning)
            MoveForward();
        else
            ReturnToBarrel();
    }

    private void MoveForward()
    {
        if (_distanceTravelled < _range)
        {
            float movement = Mathf.Min(_outboundSpeed * Time.deltaTime, _range - _distanceTravelled);

            transform.position += _direction * movement;
            _distanceTravelled += movement;
            return;
        }

        _lingerTimer += Time.deltaTime;

        if (_lingerTimer >= _lingerDuration)
            _returning = true;
    }

    private void ReturnToBarrel()
    {
        Vector3 direction = _barrelPoint.position - transform.position;

        if (direction.magnitude <= _returnDistance)
        {
            Destroy(gameObject);
            return;
        }

        direction.Normalize();

        transform.position = Vector3.MoveTowards(transform.position, _barrelPoint.position, _returnSpeed * Time.deltaTime);

        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_initialized || _barrelPoint == null)
            return;

        EntityData target = other.GetComponentInParent<EntityData>();

        if (target == null)
            return;

        EntityData owner = _barrelPoint.GetComponentInParent<EntityData>();

        if (target == owner)
            return;

        if (_returning && !_damageOnReturn)
            return;

        target.TakeDamage(_damage);
    }
}
