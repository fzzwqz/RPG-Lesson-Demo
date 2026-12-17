using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    public static Player Instance;

    public static event Action OnPlayerDeath;
    public UI ui {  get; private set; }
    public PlayerInputSet input { get; private set; }
    public Player_SkillManager skillManager { get; private set; }
    public Player_VFX vfx {  get; private set; }
    public Entity_Health health { get; private set; }
    public Entity_Combat combat { get; private set; }
    public Inventory_Player inventory { get; private set; }
    public Player_Stats stats { get; private set; }
    #region ״̬
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_BasicAttackState basicAttackState { get; private set; }
    public Player_JumpAttackState jumpAttackState { get; private set; }
    public Player_DeadState deadState { get; private set; }
    public Player_CounterAttackState counterAttackState { get; private set; }
    #endregion
    [Header("Attack details")]
    public Vector2[] attackVelocity;
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration = .1f;
    public float comboResetTime = 1;
    private Coroutine queuedAttackCo;



    [Header("Movement details")]
    public float moveSpeed;
    public float jumpForce = 5;
    public Vector2 wallJumpForce;
    [Range(0, 1)]
    public float inAirMoveMultiplier = .7f; // Should be from 0 to 1;
    [Range(0, 1)]
    public float wallSlideSlowMultiplier = .7f;
    [Space]
    public float dashDuration = .25f;
    public float dashSpeed = 20;
    public Vector2 moveInput { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        vfx = GetComponent<Player_VFX>();
        input = new PlayerInputSet();
        ui=FindAnyObjectByType<UI>();
        ui.SetupControlsUI(input);
        health = GetComponent<Entity_Health>();
        skillManager = GetComponent<Player_SkillManager>();
        combat = GetComponent<Entity_Combat>();
        inventory=GetComponent<Inventory_Player>();
        stats = GetComponent<Player_Stats>();
        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");

    }
    private void TryInteract()
    {
        Transform closest = null;
        float closetDistance = Mathf.Infinity;
        Collider2D[] objectsAround = Physics2D.OverlapCircleAll(transform.position, 1f);
        foreach (var target in objectsAround)
        {
            IInteractable itneractable = target.GetComponent<IInteractable>();
            if (itneractable == null) continue;
            float distance = Vector2.Distance(transform.position, target.transform.position);
            if (distance < closetDistance)
            {
                closetDistance = distance;
                closest = target.transform;
            }
        }
        if (closest == null) return;
        closest.GetComponent<IInteractable>().Interact();
    }
    public override void EntityDeath()
    {
        base.EntityDeath();
        stateMachine.ChangeState(deadState);
        OnPlayerDeath?.Invoke();
    }
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalJumpForce = jumpForce;
        float originalAnimSpeed=anim.speed;
        Vector2 originalWallJump = wallJumpForce;
        Vector2 originalJumpAttack = jumpAttackVelocity;

        Vector2[] originalAttackVelocity = new Vector2[attackVelocity.Length];
        Array.Copy(attackVelocity, originalAttackVelocity, attackVelocity.Length);
        float speedMultiplier = 1 - slowMultiplier;


        moveSpeed= moveSpeed * speedMultiplier;
        jumpForce=jumpForce* speedMultiplier;
        anim.speed=anim.speed*speedMultiplier;
        wallJumpForce=wallJumpForce* speedMultiplier;
        jumpAttackVelocity=jumpAttackVelocity* speedMultiplier;
        for(int i=0;i<attackVelocity.Length;i++)
        {
            attackVelocity[i]=attackVelocity[i]*speedMultiplier;
        }

        while (Time.time < slowEndTime)
            yield return null;


        moveSpeed = originalMoveSpeed;
        jumpForce=originalJumpForce;
        anim.speed = originalAnimSpeed;
        wallJumpForce = originalWallJump;
        jumpAttackVelocity = originalJumpAttack;
        for(int i=0;i<attackVelocity.Length;i++)
        {
            attackVelocity[i] = originalAttackVelocity[i];
        }
        isSlowed = false;
    }
    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);

        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }
    public void TeleportPlayer(Vector3 positon)=>transform.position = positon;
    private void OnEnable()
    {
        input.Enable();

        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;
        input.Player.Spell.performed += ctx => skillManager.shard.CreateShard();
        input.Player.Interact.performed += ctx => TryInteract();

        input.Player.QuickItemSlot_1.performed += ctx => inventory.TryUseQuickItemInSlot(1);
        input.Player.QuickItemSlot_2.performed += ctx => inventory.TryUseQuickItemInSlot(2);
    }

    private void OnDisable()
    {
        input.Disable();
    }
}
