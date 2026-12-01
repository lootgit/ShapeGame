
using UnityEngine;

public class TrailCombat : EnemyCombat
{
    [Header("Trail")]
    [SerializeField] private GameObject _trailPrefab;
    [SerializeField] private Transform _trailSpawnPoint;

    [Header("Settings")]
    [SerializeField] private float _spawnInterval = 0.2f;
    [SerializeField] private float _minimumMovementSpeed = 0.5f;
    [SerializeField] private float _trailDamage = 5f;
    [SerializeField] private float _damageInterval = 1f;
    [SerializeField] private float _trailLifetime = 3f;

    private EntityData _entityData;
    private Rigidbody _rb;
    private float _nextSpawnTime;

    private void Awake()
    {
        _entityData = GetComponent<EntityData>();
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (_trailPrefab == null || _rb == null)
            return;

        Vector3 horizontalVelocity = _rb.linearVelocity;
        horizontalVelocity.y = 0f;

        if (horizontalVelocity.magnitude < _minimumMovementSpeed)
            return;

        if (Time.time < _nextSpawnTime)
            return;

        SpawnTrail();
        _nextSpawnTime = Time.time + _spawnInterval;
    }

    private void SpawnTrail()
    {
        Vector3 spawnPosition = _trailSpawnPoint != null ? _trailSpawnPoint.position : transform.position;

        GameObject trailObject = Instantiate(_trailPrefab, spawnPosition, Quaternion.identity);

        EnemyDamageTrail trail = trailObject.GetComponent<EnemyDamageTrail>();

        if (trail != null)
        {
            trail.Initialize(_entityData, _trailDamage, _damageInterval, _trailLifetime);
        }
    }

    public override bool IsInRange(Transform target)
    {
        return false;
    }

    public override void Attack(Transform target)
    {
    }
}
