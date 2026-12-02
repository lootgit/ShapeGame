
using UnityEngine;

public class ProjectileCombat : EnemyCombat
{
    [Header("Projectile")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;

    [Header("Attack Settings")]
    [SerializeField] private float _attackRange = 10f;
    [SerializeField] private float _attackDamage = 10f;
    [SerializeField] private float _minAttackCooldown = 1.5f;
    [SerializeField] private float _maxAttackCooldown = 3.5f;
    [SerializeField] private float _projectileSpeed = 15f;
    [SerializeField] private float _projectileLifetime = 5f;

    [Header("Aim")]
    [SerializeField] private float _aimHeight = 1f;

    private float _nextAttackTime;

    public override bool IsInRange(Transform target)
    {
        if (target == null)
            return false;

        return Vector3.Distance(transform.position, target.position) <= _attackRange;
    }

    public override void Attack(Transform target)
    {
        if (target == null ||
            _projectilePrefab == null ||
            Time.time < _nextAttackTime)
            return;

        Transform spawnPoint = _firePoint != null ? _firePoint : transform;

        Vector3 targetPosition = target.position + Vector3.up * _aimHeight;
        Vector3 direction = (targetPosition - spawnPoint.position).normalized;

        GameObject projectileObject = Instantiate(_projectilePrefab, spawnPoint.position, Quaternion.LookRotation(direction));

        EnemyProjectile enemyProjectile = projectileObject.GetComponent<EnemyProjectile>();

        if (enemyProjectile != null)
        {
            EntityData owner = GetComponent<EntityData>();

            enemyProjectile.Initialize(direction, owner, _attackDamage, _projectileSpeed, _projectileLifetime);
        }

        _nextAttackTime = Time.time + Random.Range(_minAttackCooldown, _maxAttackCooldown);
    }
}
