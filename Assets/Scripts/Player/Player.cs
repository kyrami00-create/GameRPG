using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float stopDistance = 0.1f;

    private Rigidbody2D rb;
    private Vector2 targetPosition;
    private bool isMoving = false;
    private float currentSpeed;
    private bool isRunningFast = false;

    public bool isMouseOver = false;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        targetPosition = transform.position;
        currentSpeed = walkSpeed;
    }

    private void Update()
    {
        if (GameInput.Instance == null) return;

        if (GameInput.Instance.IsMouseClicked())
        {
            targetPosition = GameInput.Instance.GetMouseWorldPosition();
            isMoving = true;

            bool shouldRun = GameInput.Instance.IsDoubleClick() || GameInput.Instance.IsRunMode();
            isRunningFast = shouldRun;
            currentSpeed = shouldRun ? runSpeed : walkSpeed;
        }

        if (Vector2.Distance(transform.position, targetPosition) <= stopDistance)
        {
            StopMoving();
        }
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            Vector2 direction = GetMoveDirection();
            rb.MovePosition(rb.position + direction * currentSpeed * Time.fixedDeltaTime);
        }
    }

    public bool IsRunning() => isMoving;
    public bool IsRunningFast() => isRunningFast;

    public Vector3 GetPlayerScreenPosition()
    {
        return Camera.main.WorldToScreenPoint(transform.position);
    }

    public Vector2 GetMoveDirection()
    {
        if (!isMoving) return Vector2.zero;
        return (targetPosition - (Vector2)transform.position).normalized;
    }

    public void StopMoving()
    {
        isMoving = false;
        targetPosition = transform.position;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnMouseEnter() => isMouseOver = true;
    private void OnMouseExit() => isMouseOver = false;
}