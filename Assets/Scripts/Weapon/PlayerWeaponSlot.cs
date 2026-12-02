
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

    private void Update()
    {
        if (_rangeWeapon is RangeWeaponSO rangeWeapon)
            rangeWeapon.PassiveReload();

        GameManager.Instance?.UpdateWeaponAmmo();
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


        if (weapon is RangeWeaponSO rangeWeapon)
        {
            if (_rangeSpawnPoint == null)
            {
                Debug.LogError("Range Spawn Point is not assigned!", this);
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

        GameManager.Instance?.UpdateCurrentWeapon(weapon);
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


    public bool SwapWeapon(WeaponSO weapon, WeaponPickup.WeaponType type)
    {
        if (weapon == null || weapon._weaponPrefab == null)
            return false;

        WeaponSO oldWeapon = null;
        Transform oldInstance = null;
        Transform spawnPoint = null;

        switch (type)
        {
            case WeaponPickup.WeaponType.Melee:
                if (weapon is not MeleeWeaponSO)
                    return false;

                oldWeapon = _meleeWeapon;
                oldInstance = _meleeInstance != null ? _meleeInstance.transform : null;
                spawnPoint = _meleeSpawnPoint;
                break;

            case WeaponPickup.WeaponType.Range:
                if (weapon is not RangeWeaponSO)
                    return false;

                oldWeapon = _rangeWeapon;
                oldInstance = _rangeInstance != null ? _rangeInstance.transform : null;
                spawnPoint = _rangeSpawnPoint;
                break;

            case WeaponPickup.WeaponType.Special:
                if (weapon is not SpecialWeaponSO)
                    return false;

                oldWeapon = _specialWeapon;
                oldInstance = _specialInstance != null ? _specialInstance.transform : null;
                spawnPoint = _specialSpawnPoint;
                break;
        }

        if (spawnPoint == null)
        {
            Debug.LogError("Weapon spawn point is missing!", this);
            return false;
        }

        Vector3 dropPosition = oldInstance != null ? oldInstance.position : transform.position;

        dropPosition.y = 0.5f;

        Quaternion dropRotation = oldInstance != null ? oldInstance.rotation : transform.rotation;

        EquipWeapon(weapon);

        WeaponSO equippedWeapon = type switch
        {
            WeaponPickup.WeaponType.Melee => _meleeWeapon,
            WeaponPickup.WeaponType.Range => _rangeWeapon,
            WeaponPickup.WeaponType.Special => _specialWeapon,
            _ => null
        };

        if (equippedWeapon != weapon)
            return false;

        if (oldWeapon != null && oldWeapon != weapon && oldWeapon._weaponPrefab != null)
        {
            GameObject droppedWeapon = Instantiate(oldWeapon._weaponPrefab, dropPosition, dropRotation);

            WeaponPickup pickup = droppedWeapon.GetComponent<WeaponPickup>();

            if (pickup == null)
                pickup = droppedWeapon.AddComponent<WeaponPickup>();

            pickup.Initialize(oldWeapon);
        }

        return true;
    }

}
