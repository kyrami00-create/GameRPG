using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Idle Face Camera")]
    [SerializeField] private float idleFaceTime = 3f;
    private float idleTimer = 0f;
    private bool isLookingAtCamera = false;

    [Header("Punch Attack")]
    [SerializeField] private float punchAnimationDuration = 0.3f;
    private float punchTimer = 0f;

    [Header("Idle Mouse Deadzone")]
    [SerializeField] private float mouseDeadzone = 50f;

    private bool lastHorizontalFlip = false;
    private string lastIdleDirection = "Right";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (GameInput.Instance == null || Player.Instance == null) return;

        bool isMoving = Player.Instance.IsRunning();
        bool isRunningFast = Player.Instance.IsRunningFast();

        if (!isMoving && Player.Instance.isMouseOver)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= idleFaceTime && !isLookingAtCamera)
            {
                isLookingAtCamera = true;
                animator.Play("PlayerIdle");
                spriteRenderer.flipX = false;
                return;
            }
        }
        else
        {
            idleTimer = 0f;
            isLookingAtCamera = false;
        }

        if (isLookingAtCamera && !isMoving)
            return;

        if (punchTimer > 0)
        {
            punchTimer -= Time.deltaTime;
            return;
        }

        if (GameInput.Instance.IsAttackPressedDown())
        {
            Player.Instance.StopMoving();

            Vector3 mousePos = GameInput.Instance.GetMousePosition();
            Vector3 playerScreenPos = Player.Instance.GetPlayerScreenPosition();
            float deltaX = mousePos.x - playerScreenPos.x;
            bool mouseLeft = deltaX < 0;

            if (mouseLeft)
            {
                animator.Play("PunchLeft");
                spriteRenderer.flipX = false;
            }
            else
            {
                animator.Play("PunchRight");
                spriteRenderer.flipX = false;
            }

            punchTimer = punchAnimationDuration;
            return;
        }

        if (isMoving)
        {
            Vector2 moveDir = Player.Instance.GetMoveDirection();

            if (isRunningFast)
            {
                // БЕГ — приоритет горизонтали
                if (Mathf.Abs(moveDir.x) > 0.15f)
                {
                    bool goingRight = moveDir.x > 0;
                    animator.Play("RunRight");
                    spriteRenderer.flipX = goingRight;
                    lastHorizontalFlip = goingRight;
                }
                else if (moveDir.y > 0)
                {
                    animator.Play("RunUp");
                    spriteRenderer.flipX = false;
                }
                else
                {
                    animator.Play("RunRight");
                    spriteRenderer.flipX = lastHorizontalFlip;
                }
            }
            else
            {
                // ХОДЬБА
                if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
                {
                    if (moveDir.x < 0)
                    {
                        animator.Play("WalkLeft");
                        spriteRenderer.flipX = false;
                    }
                    else
                    {
                        animator.Play("WalkRight");
                        spriteRenderer.flipX = false;
                    }
                }
                else
                {
                    if (moveDir.y > 0)
                        animator.Play("WalkUp");
                    else
                        animator.Play("WalkDown");
                    spriteRenderer.flipX = false;
                }
            }
        }
        else
        {
            Vector3 mousePos = GameInput.Instance.GetMousePosition();
            Vector3 playerScreenPos = Player.Instance.GetPlayerScreenPosition();
            float deltaX = mousePos.x - playerScreenPos.x;

            if (deltaX > mouseDeadzone)
                lastIdleDirection = "Right";
            else if (deltaX < -mouseDeadzone)
                lastIdleDirection = "Left";

            animator.Play("Idle" + lastIdleDirection);
            spriteRenderer.flipX = false;
        }
    }
}