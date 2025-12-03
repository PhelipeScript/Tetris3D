using UnityEngine;

public class InputManager : MonoBehaviour
{
    // Eventos a serem escutados
    public System.Action OnMoveLeft;
    public System.Action OnMoveRight;
    public System.Action OnMoveDown;
    public System.Action OnRotateClockwise;
    public System.Action OnRotateCounterClockwise;
    public System.Action OnHardDrop;
    public System.Action OnHold;
    public System.Action OnPause;
    public System.Action OnRestart;

    [Header("Referências")]
    [SerializeField] private GameManager gameManager;

    [Header("Settings")]
    [SerializeField] private float moveRepeatDelay = 0.15f; // Delay para movimento contínuo
    [SerializeField] private float moveRepeatRate = 0.05f; // Taxa de repetição

    private float moveTimer = 0f;
    private bool isMovingHorizontally = false;

    private void Update()
    {
        bool canPlay = gameManager != null && gameManager.currentState == GameState.Playing;

        // Pause
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            OnPause?.Invoke();
            return;
        }

        // Restart (somente em Game Over)
        if (Input.GetKeyDown(KeyCode.R))
        {
            OnRestart?.Invoke();
            return;
        }

        if (!canPlay) return;

        HandleHorizontalMoviment();

        // Soft Drop
        if (Input.GetKey(KeyCode.DownArrow) ||  Input.GetKey(KeyCode.S))
            OnMoveDown?.Invoke();

        // Rotação
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.X))
            OnRotateClockwise?.Invoke();
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Z))
            OnRotateCounterClockwise?.Invoke();

        // Hard Drop
        if (Input.GetKeyDown(KeyCode.Space))
            OnHardDrop?.Invoke();

        // Guardar
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftShift))
            OnHold?.Invoke();
    }

    private void HandleHorizontalMoviment()
    {
        bool leftPressed = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        bool rightPressed = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);

        // primeiro input
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            OnMoveLeft?.Invoke();
            moveTimer = moveRepeatDelay;
            isMovingHorizontally = true;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            OnMoveRight?.Invoke();
            moveTimer = moveRepeatDelay;
            isMovingHorizontally = true;
        }

        // movimento contínuo
        if (isMovingHorizontally && (leftPressed || rightPressed))
        {
            moveTimer -= Time.deltaTime;

            if (moveTimer < 0f)
            {
                if (leftPressed) OnMoveLeft?.Invoke();
                if (rightPressed) OnMoveRight?.Invoke();

                moveTimer = moveRepeatRate;
            }
        }

        // Resetar quando soltar
        if (!leftPressed && !rightPressed)
        {
            isMovingHorizontally = false;
            moveTimer = 0f;
        }
    }
}
