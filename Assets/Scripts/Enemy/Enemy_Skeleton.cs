using UnityEngine;

public class Enemy_Skeleton : Enemy, ICounterable
{
    public bool canBeCountered { get => canBeStunned; }

    protected override void Awake()
    {
        base.Awake();

        idleState = new EnemyIdleState(this, stateMachine, "Idle");
        moveState = new EnemyMoveState(this, stateMachine, "Move");
        atkState = new EnemyAttackState(this, stateMachine, "Atk");
        battleState = new EnemyBattleState(this, stateMachine, "battle");
        deadState = new EnemyDeadState(this, stateMachine, "Idle");
        stunnedState = new EnemyStunnedState(this, stateMachine, "stunned");
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    public void HandleCounter()
    {
        if (canBeStunned == false) return;
        stateMachine.ChangeState(idleState);
    }
}
