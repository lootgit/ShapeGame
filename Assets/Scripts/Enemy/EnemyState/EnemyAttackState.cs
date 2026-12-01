
using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    public override void EnterState(EnemyStateMachine enemy)
    {
        enemy._movement.StopMovement();
    }

    public override void UpdateState(EnemyStateMachine enemy)
    {
        if (!enemy.IsPlayerDetected())
        {
            enemy.ChangeState(enemy._idleState);
            return;
        }

        if (!enemy._combat.IsInRange(enemy._player))
        {
            enemy.ChangeState(enemy._chaseState);
            return;
        }

        Vector3 direction = enemy._player.position - enemy.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            enemy.transform.rotation = Quaternion.Slerp(
                enemy.transform.rotation,
                Quaternion.LookRotation(direction),
                10f * Time.deltaTime
            );
        }

        enemy._combat.Attack(enemy._player);
    }

    public override void ExitState(EnemyStateMachine enemy)
    {
    }
}
