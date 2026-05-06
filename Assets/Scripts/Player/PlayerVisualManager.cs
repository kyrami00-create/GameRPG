using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisualManager : MonoBehaviour
{
    private PlayerVisual normalScript;
    private PlayerVisualSword swordScript;
    private Animator animator;

    private bool isSwordMode = false;

    public bool IsSwordMode => isSwordMode;

    private void Awake()
    {
        normalScript = GetComponent<PlayerVisual>();
        swordScript = GetComponent<PlayerVisualSword>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        normalScript.enabled = true;
        swordScript.enabled = false;

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetLayerWeight(1, 0f);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            ToggleMode();
        }
    }

    private void ToggleMode()
    {
        isSwordMode = !isSwordMode;

        if (isSwordMode)
        {
            normalScript.enabled = false;
            swordScript.enabled = true;
        }
        else
        {
            swordScript.enabled = false;
            normalScript.enabled = true;

            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetLayerWeight(1, 0f);
            }
        }
    }
}