
using UnityEngine;

[CreateAssetMenu(fileName = "New Machine Gun", menuName = "Game/Weapons/Range/MachineGun")]
public class MachineGunSO : RangeWeaponSO
{
    private float _nextFireTime;

    public override void Attack(EntityData owner)
    {
        Debug.Log("Machine Gun Fires");
        
        if (owner == null)
            return;


        if (Time.time < _nextFireTime)
            return;

        if (_ammoCount < 1f)
        {
            Debug.Log("Machine Gun: Out of ammo!");
            return;
        }

        if (_barrelPoint == null)
        {
            Debug.LogError("Machine Gun No Barrel Point");
            return;
        }

        if (_projectilePrefab == null)
        {
            Debug.LogError("No Projectie Prefab");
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

        Projectile projectileScript = projectile.GetComponent<Projectile>();

        if (projectileScript == null)
        {
            Debug.LogError("No Projectie Script");
            Destroy(projectile);
            return;
        }

        projectileScript.Initialize(damage, _range, -_barrelPoint.forward, owner);

        Debug.Log($"Machine Gun fired Damage: {damage}, Critical: {isCritical}");
    }

    public override void ResetWeapon()
    {
        base.ResetWeapon();
        _nextFireTime = 0f;
    }

}
