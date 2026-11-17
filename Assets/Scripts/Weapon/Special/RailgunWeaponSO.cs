using UnityEngine;

[CreateAssetMenu(fileName = "New Railgun", menuName = "Game/Weapons/Special/Railgun")]
public class RailgunWeaponSO : SpecialWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Railgun Fires");
    }
}