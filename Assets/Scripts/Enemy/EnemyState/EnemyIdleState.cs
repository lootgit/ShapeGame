
public class EnemyIdleState : EnemyBaseState
{
    public override void EnterState(EnemyStateMachine enemy)
    {
        enemy._movement.StopMovement();
    }

    public override void UpdateState(EnemyStateMachine enemy)
    {
        if (enemy.IsPlayerDetected())
            enemy.ChangeState(enemy._chaseState);
    }

    public override void ExitState(EnemyStateMachine enemy)
    {
    }
}
