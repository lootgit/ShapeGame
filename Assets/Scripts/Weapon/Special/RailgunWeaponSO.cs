using UnityEngine;

[CreateAssetMenu(fileName = "New Railgun", menuName = "Game/Weapons/Special/Railgun")]
public class RailgunWeaponSO : RangeWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Railgun Fires");
    }
}