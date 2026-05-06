using UnityEngine;
using UnityEngine.AI;
using Game.Utils;

public class EnemyAI : MonoBehaviour
{
    [Header("Roaming")]
    [SerializeField] private float roamingDistanceMax = 7f;
    [SerializeField] private float roamingDistanceMin = 3f;
    [SerializeField] private float roamingTimerMax = 2f;
    [SerializeField] private float idleTimerMax = 1.5f;

    private NavMeshAgent navMeshAgent;
    private Vector3 startingPosition;
    private float timer;
    private bool isRoaming = true;

    public bool IsMoving { get; private set; }
    public Vector2 MoveDirection { get; private set; }
    public bool IsRunning { get; private set; }

    private void Start()
    {

        startingPosition = transform.position;
        navMeshAgent = GetComponent<NavMeshAgent>();

        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        navMeshAgent.angularSpeed = 0;
        navMeshAgent.autoBraking = true;

        transform.rotation = Quaternion.Euler(0, 0, 0);
        timer = roamingTimerMax;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, 0);
        timer -= Time.deltaTime;

        if (isRoaming)
        {
            if (timer <= 0f || !navMeshAgent.hasPath)
            {
                isRoaming = false;
                navMeshAgent.ResetPath();
                timer = idleTimerMax;
            }
        }
        else
        {
            if (timer <= 0f)
            {
                isRoaming = true;
                Vector3 randomDir = GameUtils.GetRandomDir();
                float distance = Random.Range(roamingDistanceMin, roamingDistanceMax);
                navMeshAgent.SetDestination(startingPosition + randomDir * distance);
                timer = roamingTimerMax;
            }
        }

        IsMoving = navMeshAgent.velocity.magnitude > 0.1f;
        if (IsMoving)
        {
            MoveDirection = navMeshAgent.velocity.normalized;
        }
    }
}