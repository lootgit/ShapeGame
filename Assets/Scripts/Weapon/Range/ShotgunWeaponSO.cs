using UnityEngine;

[CreateAssetMenu(fileName = "New Shotgun", menuName = "Game/Weapons/Range/Shotgun")]
public class ShotgunWeaponSO : RangeWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Shotgun Fires");
    }
}