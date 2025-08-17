using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy;
    public EnemyState(Enemy enemy,StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy = enemy;

        rb = enemy.rb;
        anim = enemy.anim; 
    }

    protected override void UpdateAnimationParameter()
    {
        base.UpdateAnimationParameter();

        float battleAnimSpeedMuti = enemy.battleMoveSpeed / enemy.moveSpeed;

        anim.SetFloat("moveAnimInBattle", battleAnimSpeedMuti);
        anim.SetFloat("moveAnimSpeed", enemy.moveAnimSpeed);
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
    }
}
