using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed     = 3.5f;
    public float rotationSpeed = 10f;
    public float gravity       = -20f;

    [Header("Detection")]
    public float detectionRange = 10f;

    [Header("Attack")]
    public float attackRange    = 1.5f;
    public float attackCooldown = 1.2f;
    public int   attackDamage   = 10;

    private enum State { Idle, Chase, Attack }
    private State currentState = State.Idle;

    private float attackTimer  = 0f;
    private float verticalVelocity = 0f;
    private CharacterController controller;
    private Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator   = GetComponent<Animator>();

        // Match capsule to enemy size
        controller.height = 2f;
        controller.center = new Vector3(0f, 1f, 0f);
        controller.radius = 0.6f;

        // ✅ Start with a full cooldown so no instant attack on first contact
        attackTimer = 0f;
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // ✅ ADD THIS: Check if the player is dead. If yes, stop moving and do nothing.
        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.isDead)
        {
            SetAnimation("isWalking", false);
            return; 
        }

        float distance = HorizontalDistance(transform.position, player.position);

        switch (currentState)
        {
            case State.Idle:   HandleIdle(distance);   break;
            case State.Chase:  HandleChase(distance);  break;
            case State.Attack: HandleAttack(distance); break;
        }

        ApplyGravity();
    }

    // ── States ────────────────────────────────────────────────────────────────

    void HandleIdle(float distance)
    {
        SetAnimation("isWalking", false);

        if (distance <= detectionRange)
            TransitionTo(State.Chase);
    }

    void HandleChase(float distance)
    {
        SetAnimation("isWalking", true);

        if (distance > detectionRange)
        {
            TransitionTo(State.Idle);
            return;
        }

        if (distance <= attackRange)
        {
            TransitionTo(State.Attack);
            return;
        }

        FacePlayer();
        MoveTowardsPlayer();
    }

    void HandleAttack(float distance)
    {
        SetAnimation("isWalking", false);
        FacePlayer();

        // ✅ Player ran away — chase them
        if (distance > attackRange)
        {
            TransitionTo(State.Chase);
            return;
        }

        // ✅ attackTimer only counts down inside Attack state
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            PerformAttack();
            attackTimer = attackCooldown; // reset after each hit
        }
    }

    // ── Actions ───────────────────────────────────────────────────────────────

    void MoveTowardsPlayer()
    {
        Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        Vector3 direction = (targetPos - transform.position).normalized;
        controller.Move(direction * moveSpeed * Time.deltaTime);
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation   = Quaternion.Slerp(
                transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
    }

    void PerformAttack()
    {
        if (animator != null && HasParameter("attack"))
            animator.SetTrigger("attack");
        Invoke("DealDamage", 0.9f);
    }
        void DealDamage()
    {
        // Double-check the player hasn't been destroyed or deleted
        if (player == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage, transform);
            Debug.Log($"Enemy sword connected! Dealt {attackDamage} damage!");
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    float HorizontalDistance(Vector3 a, Vector3 b)
    {
        return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }

    void TransitionTo(State newState) => currentState = newState;

    void SetAnimation(string param, bool value)
    {
        if (animator != null && HasParameter(param))
            animator.SetBool(param, value);
    }

    bool HasParameter(string param)
    {
        if (animator == null) return false;
        foreach (AnimatorControllerParameter p in animator.parameters)
            if (p.name == param) return true;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
