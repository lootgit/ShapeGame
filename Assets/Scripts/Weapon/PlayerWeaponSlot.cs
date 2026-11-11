
using UnityEngine;

public class PlayerWeaponSlots : MonoBehaviour
{
    [Header("Equipped Weapons")]
    public WeaponSO _meleeWeapon;
    public WeaponSO _rangeWeapon;
    public WeaponSO _specialWeapon;

    [Header("References")]
    [SerializeField] private EntityData _owner;

    [Header("Spawn Points")]
    [SerializeField] private Transform _meleeSpawnPoint;
    [SerializeField] private Transform _rangeSpawnPoint;
    [SerializeField] private Transform _specialSpawnPoint;

    [Header("Weapon Instances")]
    [SerializeField] private GameObject _meleeInstance;
    [SerializeField] private GameObject _rangeInstance;
    [SerializeField] private GameObject _specialInstance;

    private void Start()
    {
        EquipWeapon(_rangeWeapon);
    }

    private void Update()
    {
        if (_rangeWeapon is RangeWeaponSO rangeWeapon)
            rangeWeapon.PassiveReload();
    }

    public void EquipWeapon(WeaponSO weapon)
    {
        Debug.Log("EquipWeapon called!");

        if (weapon == null)
        {
            Debug.LogError("Weapon is NULL!");
            return;
        }

        Debug.Log($"Equipping: {weapon._weaponName}");

        if (weapon._weaponPrefab == null)
        {
            Debug.LogError($"{weapon._weaponName}: Weapon Prefab is NULL!");
            return;
        }

        if (weapon is RangeWeaponSO rangeWeapon)
        {
            Debug.Log("Weapon is a Range Weapon!");

            if (_rangeSpawnPoint == null)
            {
                Debug.LogError("Range Spawn Point is NULL!");
                return;
            }

            _rangeWeapon = rangeWeapon;
            rangeWeapon.ResetWeapon();

            if (_rangeInstance != null)
                Destroy(_rangeInstance);

            _rangeInstance = Instantiate(weapon._weaponPrefab, _rangeSpawnPoint.position, _rangeSpawnPoint.rotation, _rangeSpawnPoint);

            _rangeInstance.transform.localPosition = Vector3.zero;
            _rangeInstance.transform.localRotation = Quaternion.identity;
            _rangeInstance.transform.localScale = Vector3.one;

            Debug.Log($"Weapon spawned: {_rangeInstance.name}");

            rangeWeapon.FindBarrelPoint(_rangeInstance.transform);
        }
        else if (weapon is MeleeWeaponSO)
        {
            _meleeWeapon = weapon;
            _meleeInstance = SpawnWeapon(weapon, _meleeSpawnPoint, _meleeInstance);
        }
        else if (weapon is SpecialWeaponSO)
        {
            _specialWeapon = weapon;
            _specialInstance = SpawnWeapon(weapon, _specialSpawnPoint, _specialInstance);
        }
    }

    private GameObject SpawnWeapon(WeaponSO weapon, Transform spawnPoint, GameObject oldInstance)
    {
        if (weapon._weaponPrefab == null)
        {
            Debug.LogError($"{weapon._weaponName} has no Weapon Prefab assigned!");
            return oldInstance;
        }

        if (spawnPoint == null)
        {
            Debug.LogError($"{weapon._weaponName} has no Spawn Point assigned!");
            return oldInstance;
        }

        if (oldInstance != null)
            Destroy(oldInstance);

        GameObject instance = Instantiate(weapon._weaponPrefab, spawnPoint);

        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;

        Debug.Log($"Equipped {weapon._weaponName}");

        return instance;
    }

    public void MeleeAttack()
    {
        if (_meleeWeapon == null)
            return;

        _meleeWeapon.Attack(_owner);
    }

    public void RangeAttack()
    {
        if (_rangeWeapon == null)
        {
            Debug.LogWarning("No ranged weapon equipped!");
            return;
        }

        if (_owner == null)
        {
            Debug.LogError("Player EntityData is missing!");
            return;
        }

        _rangeWeapon.Attack(_owner);
    }

    public void SpecialAttack()
    {
        if (_specialWeapon == null)
            return;

        _specialWeapon.Attack(_owner);
    }
}
