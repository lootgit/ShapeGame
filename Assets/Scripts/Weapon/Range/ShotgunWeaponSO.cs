
using UnityEngine;

[CreateAssetMenu(fileName = "New Shotgun", menuName = "Game/Weapons/Range/Shotgun")]
public class ShotgunWeaponSO : RangeWeaponSO
{
    [Header("Shotgun Settings")]
    [SerializeField] private int _projectileCount = 7;
    [SerializeField] private float _spreadAngle = 20f;

    private float _nextFireTime;

    public override void Attack(EntityData owner)
    {
        if (owner == null)
            return;

        if (Time.time < _nextFireTime)
            return;

        if (_ammoCount < 1f)
        {
            Debug.Log("Shotgun: Out of ammo!");
            return;
        }

        if (_barrelPoint == null)
        {
            Debug.LogError("Shotgun: No Barrel Point!");
            return;
        }

        if (_projectilePrefab == null)
        {
            Debug.LogError("Shotgun: No Projectile Prefab!");
            return;
        }

        RegisterAttack();
        _ammoCount -= 1f;

        float firingSpeed = _firingSpeed * owner._firingSpeed._totalValue;
        firingSpeed = Mathf.Max(0.01f, firingSpeed);

        _nextFireTime = Time.time + (1f / firingSpeed);

        float damage = _damage * owner._weaponDamage._totalValue;

        owner.CriticalCalculation(out bool isCritical);

        if (isCritical)
            damage *= owner._weaponCriticalDamage._totalValue;

        for (int i = 0; i < _projectileCount; i++)
        {
            Vector3 spread = Random.insideUnitCircle * _spreadAngle;

            float spreadY = Random.Range(-_spreadAngle, _spreadAngle);

            Quaternion spreadRotation = Quaternion.Euler(0f, spreadY, 0f);

            Vector3 direction = _barrelPoint.rotation * spreadRotation * Vector3.back;

            GameObject projectile = Instantiate(_projectilePrefab, _barrelPoint.position, Quaternion.LookRotation(direction));

            Projectile projectileScript = projectile.GetComponent<Projectile>();

            if (projectileScript == null)
            {
                Debug.LogError("Shotgun: Projectile component missing!");
                Destroy(projectile);
                continue;
            }

            projectileScript.Initialize(damage, _range, direction, owner);
        }

        Debug.Log($"Shotgun fired {_projectileCount} projectiles!");
    }

    public override void ResetWeapon()
    {
        base.ResetWeapon();
        _nextFireTime = 0f;
    }
}
