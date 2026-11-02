using UnityEngine;

public abstract class MeleeWeaponSO : WeaponSO
{
    [Header("Melee Settings")]
    public float _attackRange = 2f;
    public float _attackRadius = 1f;
}