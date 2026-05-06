using UnityEngine;
using UnityEngine.AI;

public class EnemyAggro : MonoBehaviour
{
    [Header("Aggro Settings")]
    [SerializeField] private bool aggroEnabled = true;
    [SerializeField] private Vector2 aggroRange = new Vector2(25f, 25f);
    [SerializeField] private Vector2 loseAggroRange = new Vector2(30f, 20f);
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private Vector2 stoppingDistance = new Vector2(4f, 4f);
    [SerializeField] private float maxPathDistance = 40f;
    [SerializeField] private float stuckCheckTime = 1.5f;
    [SerializeField] private Vector2 slowDistance = new Vector2(5f, 5f);

    private NavMeshAgent navMeshAgent;
    private Transform player;
    private bool isAggro = false;
    private EnemyAI enemyAI;
    private float stuckTimer = 0f;

    public bool IsAggro => isAggro;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyAI = GetComponent<EnemyAI>();

        if (Player.Instance != null)
            player = Player.Instance.transform;
    }

    private void Update()
    {
        if (player == null || enemyAI == null) return;

        Vector2 delta = player.position - transform.position;
        float scaledX = delta.x / aggroRange.x;
        float scaledY = delta.y / aggroRange.y;
        float ellipticalDistance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);

        // Проверка агро по эллипсу
        bool inAggroRange = ellipticalDistance <= 1f;

        // Проверка потери агро
        scaledX = delta.x / loseAggroRange.x;
        scaledY = delta.y / loseAggroRange.y;
        float loseEllipticalDistance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
        bool outOfLoseRange = loseEllipticalDistance > 1f;

        if (aggroEnabled && inAggroRange)
        {
            isAggro = true;
            stuckTimer = 0f;
        }

        if (outOfLoseRange)
        {
            isAggro = false;
        }

        if (isAggro)
        {
            // Stopping distance — берём среднее
            float avgStopping = (stoppingDistance.x + stoppingDistance.y) / 2f;
            navMeshAgent.stoppingDistance = avgStopping;
            navMeshAgent.SetDestination(player.position);

            // Проверка замедления
            scaledX = delta.x / slowDistance.x;
            scaledY = delta.y / slowDistance.y;
            float slowElliptical = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);

            if (slowElliptical <= 1f)
                navMeshAgent.speed = walkSpeed;
            else
                navMeshAgent.speed = runSpeed;

            enemyAI.enabled = false;

            NavMeshPath path = new NavMeshPath();
            navMeshAgent.CalculatePath(player.position, path);

            if (path.status != NavMeshPathStatus.PathComplete || GetPathDistance(path) > maxPathDistance)
            {
                stuckTimer += Time.deltaTime;
                if (stuckTimer >= stuckCheckTime)
                {
                    isAggro = false;
                    stuckTimer = 0f;
                }
            }
            else
            {
                stuckTimer = 0f;
            }
        }
        else
        {
            navMeshAgent.stoppingDistance = 0f;
            enemyAI.enabled = true;
        }
    }

    private float GetPathDistance(NavMeshPath path)
    {
        if (path.corners.Length < 2) return 0f;
        float distance = 0f;
        for (int i = 1; i < path.corners.Length; i++)
            distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        return distance;
    }

    public void ForceDeaggro()
    {
        isAggro = false;
        stuckTimer = 0f;
        navMeshAgent.ResetPath();
        if (enemyAI != null) enemyAI.enabled = true;
    }

    private void OnDrawGizmosSelected()
    {
        // Агро-зона (красный эллипс)
        DrawEllipse(Color.red, aggroRange);

        // Потеря агро (жёлтый эллипс)
        DrawEllipse(Color.yellow, loseAggroRange);

        // Замедление (синий эллипс)
        DrawEllipse(Color.blue, slowDistance);

        // Дистанция остановки (зелёный эллипс)
        DrawEllipse(Color.green, stoppingDistance);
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