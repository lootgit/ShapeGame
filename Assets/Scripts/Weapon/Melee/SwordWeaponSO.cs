using UnityEngine;

[CreateAssetMenu(fileName = "New Sword", menuName = "Game/Weapons/Melee/Sword")]
public class SwordWeaponSO : MeleeWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Sword Attack");
    }
}