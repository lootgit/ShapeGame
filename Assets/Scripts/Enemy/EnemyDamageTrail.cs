
using UnityEngine;

public class EnemyDamageTrail : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private float _damage = 5f;
    [SerializeField] private float _damageInterval = 1f;
    [SerializeField] private float _lifetime = 3f;

    private EntityData _owner;
    private float _nextDamageTime;

    public void Initialize(EntityData owner, float damage, float damageInterval, float lifetime)
    {
        _owner = owner;
        _damage = damage;
        _damageInterval = damageInterval;
        _lifetime = lifetime;

        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerStay(Collider other)
    {
        if (Time.time < _nextDamageTime)
            return;

        EntityData target = other.GetComponentInParent<EntityData>();

        if (target == null || target == _owner)
            return;

        if (_owner != null && target._isEnemy == _owner._isEnemy)
            return;

        target.TakeDamage(_damage);
        _nextDamageTime = Time.time + _damageInterval;
    }
}
