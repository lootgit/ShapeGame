
public class EnemyChaseState : EnemyBaseState
{
    public override void EnterState(EnemyStateMachine enemy)
    {
    }

    public override void UpdateState(EnemyStateMachine enemy)
    {
        if (!enemy.IsPlayerDetected())
        {
            enemy.ChangeState(enemy._idleState);
            return;
        }

        if (enemy._combat.IsInRange(enemy._player))
        {
            enemy.ChangeState(enemy._attackState);
            return;
        }

        enemy._movement.MoveToTarget(enemy._player);
    }

    public override void ExitState(EnemyStateMachine enemy)
    {
        enemy._movement.StopMovement();
    }
}
