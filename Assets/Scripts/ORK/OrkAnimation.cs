using UnityEngine;
using UnityEngine.AI;

public class OrkAnimation : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private EnemyAI enemyAI;
    private EnemyAggro enemyAggro;
    private OrkCombat orkCombat;
    private NavMeshAgent navMeshAgent;

    [Header("Speed Thresholds")]
    [SerializeField] private float walkSpeedMin = 0.05f;
    [SerializeField] private float runSpeedMin = 2.0f;

    [Header("Direction")]
    [SerializeField] private float directionDeadzone = 0.3f;

    private string lastDirection = "Down";
    private string currentAnimation = "";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyAI = GetComponentInParent<EnemyAI>();
        enemyAggro = GetComponentInParent<EnemyAggro>();
        orkCombat = GetComponentInParent<OrkCombat>();
        navMeshAgent = GetComponentInParent<NavMeshAgent>();
    }

    private void Update()
    {
        if (navMeshAgent == null) return;
        if (orkCombat != null && (orkCombat.IsAttacking || orkCombat.IsDead)) return;

        float currentSpeed = navMeshAgent.velocity.magnitude;
        bool isMoving = currentSpeed > walkSpeedMin;
        bool isRunning = currentSpeed > runSpeedMin;

        Vector2 moveDir;
        if (enemyAI != null && enemyAI.enabled)
            moveDir = enemyAI.MoveDirection;
        else if (currentSpeed > 0.05f)
            moveDir = navMeshAgent.velocity.normalized;
        else
            moveDir = Vector2.zero;

        string direction = lastDirection;
        if (isMoving && moveDir.magnitude > 0.1f)
        {
            float absX = Mathf.Abs(moveDir.x);
            float absY = Mathf.Abs(moveDir.y);

            if (absX > absY + directionDeadzone)
                direction = moveDir.x > 0 ? "Right" : "Left";
            else if (absY > absX + directionDeadzone)
                direction = moveDir.y > 0 ? "Up" : "Down";
        }

        string newAnimation;
        if (!isMoving)
            newAnimation = "OrkIdle";
        else
            newAnimation = (isRunning ? "OrkRun" : "OrkWalk") + direction;

        if (newAnimation != currentAnimation)
        {
            currentAnimation = newAnimation;
            lastDirection = direction;
            animator.Play(newAnimation, 0, 0f);
        }

        spriteRenderer.flipX = false;
    }
}