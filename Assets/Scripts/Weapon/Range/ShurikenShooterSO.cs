
using UnityEngine;

[CreateAssetMenu(fileName = "New Shuriken Shooter", menuName = "Game/Weapons/Range/ShurikenShooter")]
public class ShurikenShooterSO : RangeWeaponSO
{
    private float _nextFireTime;

    public override void Attack(EntityData owner)
    {
        if (owner == null)
            return;

        if (Time.time < _nextFireTime)
            return;

        if (_ammoCount < 1f)
        {
            Debug.Log("Shuriken Shooter: Out of ammo!");
            return;
        }

        if (_barrelPoint == null)
        {
            Debug.LogError("Shuriken Shooter: No Barrel Point!");
            return;
        }

        if (_projectilePrefab == null)
        {
            Debug.LogError("Shuriken Shooter: No Projectile Prefab!");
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

        GameObject projectile = Instantiate(_projectilePrefab, _barrelPoint.position, _barrelPoint.rotation);

        ShurikenProjectile shuriken = projectile.GetComponent<ShurikenProjectile>();

        if (shuriken == null)
        {
            Debug.LogError("Shuriken Projectile component missing!");
            Destroy(projectile);
            return;
        }

        shuriken.Initialize(damage, _range, -_barrelPoint.forward, _barrelPoint);
    }

    public override void ResetWeapon()
    {
        base.ResetWeapon();
        _nextFireTime = 0f;
    }
}
