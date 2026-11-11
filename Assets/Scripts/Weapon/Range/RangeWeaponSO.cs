
using UnityEngine;

public abstract class RangeWeaponSO : WeaponSO
{
    [Header("Ammo")]
    public float _ammoCount = 5f;
    public float _maxAmmo = 5f;

    [Header("Passive Reload")]
    public float _reloadSpeed = 1f;
    public float _reloadDelay = 2f;

    [Header("Projectile")]
    public float _range = 20f;
    public Transform _barrelPoint;
    public GameObject _projectilePrefab;

    [Header("Barrel Search")]
    [SerializeField] private string _barrelPointName = "BarrelPoint";

    private float _lastAttackTime;

    public void FindBarrelPoint(Transform weapon)
    {
        if (weapon == null)
            return;

        _barrelPoint = null;

        foreach (Transform child in weapon.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == "BarrelPoint")
            {
                _barrelPoint = child;
                Debug.Log($"BarrelPoint found {child.name}");
                return;
            }
        }

        Debug.LogError($"BarrelPoint not found inside weapon prefab {weapon.name}");
    }

    public void RegisterAttack()
    {
        _lastAttackTime = Time.time;
    }

    public virtual void PassiveReload()
    {
        if (_ammoCount >= _maxAmmo)
            return;

        if (Time.time < _lastAttackTime + _reloadDelay)
            return;

        _ammoCount = Mathf.Min(_ammoCount + _reloadSpeed * Time.deltaTime,_maxAmmo);
    }
    public virtual void ResetWeapon()
    {
        _ammoCount = _maxAmmo;
        _lastAttackTime = 0f;
        _barrelPoint = null;
    }
}
