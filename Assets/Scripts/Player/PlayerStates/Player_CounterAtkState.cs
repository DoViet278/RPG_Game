using UnityEngine;

public class Player_CounterAtkState : PlayerState
{
    private Player_Combat player_Combat;
    private bool counteredSomebody;
    public Player_CounterAtkState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        player_Combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        counteredSomebody = player_Combat.CounterAttackPerformed();
        anim.SetBool("counterAttackPerformed", counteredSomebody);
        stateTimer = player_Combat.GetCounterRecovery();
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(0, rb.linearVelocity.y);

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }

        if(stateTimer < 0 && counteredSomebody == false)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

}
