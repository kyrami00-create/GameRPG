using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;

    [SerializeField] private float doubleClickTime = 0.35f;
    [SerializeField] private float runModeDuration = 2f;

    private Coroutine doubleClickCoroutine;
    private bool isDoubleClick = false;
    private bool isRunMode = false;
    private float runModeTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
    }

    private void Update()
    {
        if (isRunMode)
        {
            runModeTimer -= Time.deltaTime;
            if (runModeTimer <= 0f)
            {
                isRunMode = false;
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (isRunMode)
            {
                runModeTimer = runModeDuration;
            }

            if (doubleClickCoroutine != null)
            {
                StopCoroutine(doubleClickCoroutine);
                doubleClickCoroutine = null;
                isDoubleClick = true;
                isRunMode = true;
                runModeTimer = runModeDuration;
            }
            else
            {
                isDoubleClick = false;
                doubleClickCoroutine = StartCoroutine(ResetDoubleClickTimer());
            }
        }
    }

    private IEnumerator ResetDoubleClickTimer()
    {
        yield return new WaitForSeconds(doubleClickTime);
        doubleClickCoroutine = null;
    }

    public bool IsDoubleClick() => isDoubleClick;
    public bool IsRunMode() => isRunMode;

    public Vector2 GetMovementVector() => playerInputActions.Player.Move.ReadValue<Vector2>();
    public Vector3 GetMousePosition() => Mouse.current.position.ReadValue();

    public Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseScreenPos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(mouseScreenPos);
    }

    public bool IsMouseClicked() => Mouse.current.leftButton.wasPressedThisFrame;

    private void OnDisable()
    {
        playerInputActions?.Disable();
    }

    private void OnDestroy()
    {
        playerInputActions?.Dispose();
    }

    public bool IsEquipSwordPressed()
    {
        return Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame;
    }

    public bool IsAttackPressed()
    {
        return Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
    }

    public bool IsAttackPressedDown()
    {
        return Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
    }

    public bool IsAttackPressedUp()
    {
        return Mouse.current != null && Mouse.current.rightButton.wasReleasedThisFrame;
    }
}