
using System.Collections.Generic;
using UnityEngine;

public class ShurikenProjectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _outboundSpeed = 20f;
    [SerializeField] private float _returnSpeed = 25f;
    [SerializeField] private float _lingerDuration = 1f;
    [SerializeField] private float _returnDistance = 0.5f;

    [Header("Damage")]
    [SerializeField] private float _damageInterval = 0.1f;
    [SerializeField] private float _hitRadius = 0.5f;
    [SerializeField] private bool _damageOnReturn = false;
    [SerializeField] private LayerMask _hitLayers = ~0;

    private Transform _barrelPoint;
    private Vector3 _direction;

    private float _damage;
    private float _range;
    private float _distanceTravelled;
    private float _lingerTimer;

    private bool _returning;
    private bool _initialized;

    private Dictionary<EntityData, float> _nextDamageTime = new();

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

            CheckHit(_direction, movement);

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
        Vector3 toBarrel = _barrelPoint.position - transform.position;

        if (toBarrel.magnitude <= _returnDistance)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = toBarrel.normalized;

        float movement = Mathf.Min(_returnSpeed * Time.deltaTime, toBarrel.magnitude);

        if (_damageOnReturn)
            CheckHit(direction, movement);

        transform.position = Vector3.MoveTowards(transform.position, _barrelPoint.position, movement);

        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void CheckHit(Vector3 direction, float distance)
    {
        EntityData owner = _barrelPoint.GetComponentInParent<EntityData>();

        if (owner == null)
            return;

        RaycastHit[] hits = Physics.SphereCastAll(transform.position, _hitRadius, direction, distance, _hitLayers, QueryTriggerInteraction.Collide);

        foreach (RaycastHit hit in hits)
        {
            EntityData target = hit.collider.GetComponentInParent<EntityData>();

            if (target == null || target == owner)
                continue;

            if (target._isEnemy == owner._isEnemy)
                continue;

            if (_nextDamageTime.TryGetValue(target, out float nextTime))
            {
                if (Time.time < nextTime)
                    continue;
            }

            target.TakeDamage(_damage);

            _nextDamageTime[target] = Time.time + _damageInterval;
        }
    }
}
