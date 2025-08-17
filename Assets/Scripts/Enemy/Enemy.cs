using System;
using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    public EnemyIdleState idleState;
    public EnemyMoveState moveState;
    public EnemyAttackState atkState;
    public EnemyBattleState battleState;
    public EnemyDeadState deadState;
    public EnemyStunnedState stunnedState;

    [Header("Battle details")]
    public float battleMoveSpeed = 3;
    public float atkDistance = 2;
    public float battleTimeDuration = 5;
    public float minRetreatDistance = 1;
    public Vector2 retreatVelocity;

    [Header("Stunned details")]
    public float stunnedDuration = 1;
    public Vector2 stunnedVelocity = new Vector2(7, 7);
    [SerializeField] protected bool canBeStunned;

    [Header("Movement Details")]
    public float idleTime = 2;
    public float moveSpeed = 1.4f;
    [Range(0f, 2f)]
    public float moveAnimSpeed;


    [Header("Player Detection")]
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform playerCheckPos;
    [SerializeField] private float playerDistance;

    public Transform player { get; private set; }

    public void EnableCounterWindow(bool enable) => canBeStunned = enable;

    protected override IEnumerator SlowDownEntity(float duration, float slowMutiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalBattleSpeed = battleMoveSpeed;
        float originalAnimSpeed = anim.speed;

        float speedMutiplier = 1 - slowMutiplier;

        moveSpeed = moveSpeed * slowMutiplier;
        battleMoveSpeed = battleMoveSpeed * slowMutiplier;
        anim.speed = anim.speed * slowMutiplier;

        yield return new WaitForSeconds(slowMutiplier);

        moveSpeed = originalMoveSpeed;
        battleMoveSpeed = originalBattleSpeed;
        anim.speed = originalAnimSpeed;
    }

    public override void EntityDeath()
    {
        base.EntityDeath();

        stateMachine.ChangeState(deadState);
    }

    private void HandlePlayerDead()
    {
        stateMachine.ChangeState(idleState);    
    }
    public void TryEnterBattleState(Transform player)
    {
        if (stateMachine.currentState == battleState) return;
        if (stateMachine.currentState == atkState) return;

        this.player = player;
        stateMachine.ChangeState(battleState);
    }

    public Transform GetReferencePlayer()
    {
        if(player == null)
        {
            player = PlayerDetection().transform;
        }

        return player;
    }
    public RaycastHit2D PlayerDetection()
    {
        RaycastHit2D hit;
        hit = Physics2D.Raycast(playerCheckPos.position, Vector2.right * facingDir, playerDistance, whatIsPlayer | whatIsGround);
        if( hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player"))
        {
            return default;
        }
        return hit;

    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheckPos.position, new Vector3(playerCheckPos.position.x + (facingDir * playerDistance), playerCheckPos.position.y, playerCheckPos.position.z));
    }

    private void OnEnable()
    {
        Player.onPlayerDead += HandlePlayerDead;
    }

    private void OnDisable()
    {
        Player.onPlayerDead -= HandlePlayerDead;
    }
}
