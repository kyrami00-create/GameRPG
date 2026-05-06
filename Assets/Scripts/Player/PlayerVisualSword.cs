using UnityEngine;

public class PlayerVisualSword : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerVisual normalScript;

    [SerializeField] private float comboWindow = 0.8f;

    private int attackCombo = 0;
    private float lastAttackTime = 0f;
    private float attackTimer = 0f;

    public void OnAttackFinished()
    {
        attackTimer = 0f;
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalScript = GetComponent<PlayerVisual>();
    }

    private void OnEnable()
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetLayerWeight(1, 1f);
            animator.Play("SwordIdle", 1);
        }
        FaceMouse();
        attackTimer = 0f;
        attackCombo = 0;
    }

    private void Update()
    {
        if (Player.Instance == null) return;
        if (animator == null || animator.runtimeAnimatorController == null) return;

        bool isMoving = Player.Instance.IsRunning();
        bool isRunningFast = Player.Instance.IsRunningFast();

        if (isRunningFast && isMoving)
        {
            normalScript.enabled = true;
            animator.SetLayerWeight(1, 0f);
            return;
        }
        else
        {
            normalScript.enabled = false;
            animator.SetLayerWeight(1, 1f);
        }

        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
            return;
        }

        if (Time.time - lastAttackTime > comboWindow)
            attackCombo = 0;

        if (GameInput.Instance != null && GameInput.Instance.IsAttackPressed())
        {
            Player.Instance.StopMoving();
            FaceMouse();

            attackCombo = (attackCombo % 3) + 1;
            lastAttackTime = Time.time;

            string attackAnim;
            if (attackCombo == 1)
                attackAnim = "SwordAttack1";
            else if (attackCombo == 2)
                attackAnim = "SwordAttack2";
            else
                attackAnim = "SwordAttack3";

            animator.Play(attackAnim, 1);
            attackTimer = 0.5f;
            return;
        }

        if (isMoving)
        {
            Vector2 moveDir = Player.Instance.GetMoveDirection();

            if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
            {
                animator.Play("SwordWalkLeft", 1);
                spriteRenderer.flipX = moveDir.x > 0;
            }
            else if (moveDir.y > 0)
            {
                animator.Play("SwordWalkUp", 1);
                spriteRenderer.flipX = false;
            }
            else
            {
                animator.Play("SwordWalkDown", 1);
                spriteRenderer.flipX = false;
            }
        }
        else
        {
            animator.Play("SwordIdle", 1);
            FaceMouse();
        }
    }

    private void FaceMouse()
    {
        if (GameInput.Instance == null) return;
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerScreenPos = Player.Instance.GetPlayerScreenPosition();
        spriteRenderer.flipX = mousePos.x > playerScreenPos.x;
    }
}