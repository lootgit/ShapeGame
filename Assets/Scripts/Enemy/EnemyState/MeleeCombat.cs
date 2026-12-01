
using UnityEngine;

public class MeleeCombat : EnemyCombat
{
    [Header("Attack")]
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private float _attackDamage = 10f;
    [SerializeField] private float _attackCooldown = 1.5f;

    private float _nextAttackTime;

    public override bool IsInRange(Transform target)
    {
        if (target == null)
            return false;

        return Vector3.Distance(transform.position, target.position) <= _attackRange;
    }

    public override void Attack(Transform target)
    {
        if (target == null || Time.time < _nextAttackTime)
            return;

        EntityData targetData = target.GetComponent<EntityData>();

        if (targetData == null || targetData._isEnemy)
            return;

        targetData.TakeDamage(_attackDamage);

        _nextAttackTime = Time.time + _attackCooldown;
    }
}
