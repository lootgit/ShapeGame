using UnityEngine;

public class PlayerWeaponSlots : MonoBehaviour
{
    public WeaponSO _meleeWeapon;
    public WeaponSO _rangeWeapon;
    public WeaponSO _specialWeapon;

    [SerializeField] private EntityData _owner;

    public void EquipWeapon(WeaponSO weapon)
    {
        if (weapon == null)
            return;

        if (weapon is MeleeWeaponSO)
            _meleeWeapon = weapon;
        else if (weapon is RangeWeaponSO)
            _rangeWeapon = weapon;
        else if (weapon is SpecialWeaponSO)
            _specialWeapon = weapon;
    }

    public void MeleeAttack()
    {
        _meleeWeapon?.Attack(_owner);
    }

    public void RangeAttack()
    {
        _rangeWeapon?.Attack(_owner);
    }

    public void SpecialAttack()
    {
        _specialWeapon?.Attack(_owner);
    }
}