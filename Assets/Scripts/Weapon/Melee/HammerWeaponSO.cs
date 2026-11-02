using UnityEngine;

[CreateAssetMenu(fileName = "New Hammer", menuName = "Game/Weapons/Melee/Hammer")]
public class HammerWeapon : MeleeWeaponSO
{
    [Header("Hammer Settings")]
    public float _forward = 10f;
    public float _radius = 5f;

    public override void Attack(EntityData owner)
    {
        Debug.Log("Hammer Attack");
    }
}