using UnityEngine;

[CreateAssetMenu(fileName = "New Missle", menuName = "Game/Weapons/Special/Missile")]
public class MissileWeaponSO : SpecialWeaponSO
{
    public override void Attack(EntityData owner)
    {
        Debug.Log("Missile Fires");
    }
}