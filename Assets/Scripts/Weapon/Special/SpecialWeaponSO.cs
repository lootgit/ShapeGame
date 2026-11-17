using UnityEngine;

public abstract class SpecialWeaponSO : WeaponSO
{
    [Header("Projectile")]
    public float _range = 20f;
    public Transform _barrelPoint;
    public GameObject _projectilePrefab;

    [Header("Barrel Search")]
    [SerializeField] private string _barrelPointName = "BarrelPoint";
    public float _cooldown = 5f;
}