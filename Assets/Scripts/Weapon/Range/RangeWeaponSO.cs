using UnityEngine;

public abstract class RangeWeaponSO : WeaponSO
{
    public float _ammoCount = 5f;
    public float _reloadSpeed = 1f;
    public float _range = 20f;
    public Transform _barrelPoint;
    public GameObject _projectilePrefab;
    
}