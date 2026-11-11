using UnityEngine;

public class WeaponPickup : MonoBehaviour, IPickupable
{
    public enum WeaponType
    {
        Melee,
        Range,
        Special
    }

    [Header("Weapon")]
    [SerializeField] private WeaponSO _weapon;
    [SerializeField] private WeaponType _weaponType;

    public void Initialize(WeaponSO weapon)
    {
        _weapon = weapon;

        if (weapon is MeleeWeaponSO)
            _weaponType = WeaponType.Melee;
        else if (weapon is RangeWeaponSO)
            _weaponType = WeaponType.Range;
        else if (weapon is SpecialWeaponSO)
            _weaponType = WeaponType.Special;
    }

    public void Interact(PlayerWeaponSlots player)
    {
        if (_weapon == null || player == null)
            return;

        bool correctType =
            (_weaponType == WeaponType.Melee && _weapon is MeleeWeaponSO) ||
            (_weaponType == WeaponType.Range && _weapon is RangeWeaponSO) ||
            (_weaponType == WeaponType.Special && _weapon is SpecialWeaponSO);

        if (!correctType)
            return;

        if (player.SwapWeapon(_weapon, _weaponType))
            Destroy(gameObject);
    }
}