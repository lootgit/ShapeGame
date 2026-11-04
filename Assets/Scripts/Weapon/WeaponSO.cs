using UnityEngine;

public abstract class WeaponSO : ScriptableObject
{
    [Header("Information")]
    public string _weaponName;
    public Sprite _weaponIcon;
    public GameObject _weaponPrefab;

    [Header("Stats")]
    public float _damage = 10f;
    public float _firingSpeed = 1f;
    public float _criticalChance = 0;
    public float _criticalDamage = 2f;
    public int _level = 1;

    public abstract void Attack(EntityData owner);
}