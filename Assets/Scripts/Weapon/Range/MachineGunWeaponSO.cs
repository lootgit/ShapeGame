using UnityEngine;

[CreateAssetMenu(fileName = "New Machine Gun", menuName = "Game/Weapons/Range/MachineGun")]
public class MachineGunSO : RangeWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Machine Gun Fires");
    }
}