using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class OrkCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Vector2 attackRange = new Vector2(4.35f, 4.87f);
    [SerializeField] private Vector2 runAttackRange = new Vector2(5f, 5.74f);
    [SerializeField] private float attackCooldown = 1.2f;

    private NavMeshAgent navMeshAgent;
    private EnemyAggro enemyAggro;
    private Animator animator;
    private Transform player;

    private float lastAttackTime = -10f;
    private bool isAttacking = false;

    public string AttackDirection { get; private set; } = "Down";
    public bool IsAttacking => isAttacking;
    public bool IsDead { get; private set; }

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyAggro = GetComponent<EnemyAggro>();
        player = Player.Instance?.transform;
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (player == null || enemyAggro == null || IsDead) return;
        if (!enemyAggro.IsAggro) return;
        if (isAttacking) return;
        if (Time.time - lastAttackTime < attackCooldown) return;

        Vector2 delta = player.position - transform.position;
        float scaledX = delta.x / attackRange.x;
        float scaledY = delta.y / attackRange.y;
        float ellipticalDistance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);

        Vector2 dirToPlayer = delta.normalized;
        AttackDirection = GetDirectionName(dirToPlayer);

        if (ellipticalDistance <= 1f)
            StartCoroutine(PerformAttack("OrkAttack"));
        else
        {
            scaledX = delta.x / runAttackRange.x;
            scaledY = delta.y / runAttackRange.y;
            float runElliptical = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
            if (runElliptical <= 1f)
                StartCoroutine(PerformAttack("OrkRunAttack"));
        }
    }

    private IEnumerator PerformAttack(string attackType)
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        string animName = attackType + AttackDirection;
        if (animator != null)
            animator.Play(animName, 0, 0f);

        yield return new WaitForSeconds(GetAnimationDuration(attackType));
        isAttacking = false;
    }

    private float GetAnimationDuration(string attackType)
    {
        switch (attackType)
        {
            case "OrkAttack": return 0.5f;
            case "OrkRunAttack": return 0.7f;
            default: return 0.5f;
        }
    }

    private string GetDirectionName(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0 ? "Right" : "Left";
        else
            return dir.y > 0 ? "Up" : "Down";
    }

    public void Die()
    {
        IsDead = true;
        StopAllCoroutines();
        navMeshAgent.ResetPath();

        string deathAnim = "OrkDeath" + AttackDirection;
        if (animator != null)
            animator.Play(deathAnim, 0, 0f);

        enemyAggro.enabled = false;
        GetComponent<EnemyAI>().enabled = false;
        this.enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        // Атака стоя (красный эллипс)
        DrawEllipse(Color.red, attackRange);

        // Атака с разбега (оранжевый эллипс)
        DrawEllipse(new Color(1f, 0.5f, 0f), runAttackRange);
    }

    private void DrawEllipse(Color color, Vector2 radius)
    {
        Gizmos.color = color;
        int segments = 32;
        float angleStep = 360f / segments;
        Vector3 prevPoint = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius.x,
                Mathf.Sin(angle) * radius.y,
                0
            );
            point += transform.position;

            if (i > 0)
                Gizmos.DrawLine(prevPoint, point);

            prevPoint = point;
        }
    }
}