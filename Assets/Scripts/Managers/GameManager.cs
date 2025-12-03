using UnityEngine;
using System.Collections.Generic;

public enum GameState
{
    Menu, 
    Playing,
    Paused,
    GameOver,
}

public class GameManager : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Grid grid;
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private VFXManager vfxManager;

    [Header("Configurações de Gameplay")]
    [SerializeField] private float initialFallSpeed = 1.0f;
    [SerializeField] private float fallSpeedMultiplier = 0.9f; // reduz 10% a cada nível
    [SerializeField] private float softDropMultiplier = 10f;
    [SerializeField] private float lockDelay = 0.5f;
    [SerializeField] private int maxLockResets = 15;

    [Header("Ghost Piece")]
    [SerializeField] private Material ghostMaterial;

    // Estado do jogo 
    public GameState currentState = GameState.Playing;
    private Tetromino activeTetromino;
    private Tetromino ghostTetromino; // preview de onde vai cair
    private Tetromino heldTetromino;
    private TetrominoData heldTetrominoData;
    private bool canHold = true;
    private int lockResetCount = 0;

    // Timing 
    private float fallTimer = 0f;
    private float currentFallSpeed;
    private float lockTimer = 0f;
    private bool isLocking = false;

    // Pontuação e Níveis
    private int score = 0;
    private int level = 1;
    private int linesCleared = 0;
    private int combo = 0;


    private void Start()
    {
        currentFallSpeed = initialFallSpeed;
        UpdateUI();
        SpawnNewTetromino();
        SetupInputCallbacks();
    }

    private void SetupInputCallbacks()
    {
        inputManager.OnMoveLeft += () => MoveTetromino(Vector2Int.left);
        inputManager.OnMoveRight += () => MoveTetromino(Vector2Int.right);
        inputManager.OnMoveDown += () => SoftDrop();
        inputManager.OnRotateClockwise += () => RotateTetromino(1);
        inputManager.OnRotateCounterClockwise += () => RotateTetromino(-1);
        inputManager.OnHardDrop += () => HardDrop();
        inputManager.OnHold += () => HoldTetromino();
        inputManager.OnPause += () => TogglePause();
        inputManager.OnRestart += () => RestartGame();
    }

    private void Update()
    {
        if (currentState != GameState.Playing) return;
        if (activeTetromino == null) return;

        fallTimer += Time.deltaTime;

        if (fallTimer >= currentFallSpeed)
        {
            fallTimer = 0f;
            Fall();
        }

        if (isLocking)
        {
            lockTimer += Time.deltaTime;
            if (lockTimer >= lockDelay)
                LockTetromino();
        }
    }

    /// <summary>
    /// Spawna nova peça 
    /// </summary>
    private void SpawnNewTetromino()
    {
        activeTetromino = spawnManager.SpawnTetromino();
        canHold = true;
        isLocking = false;
        lockTimer = 0f;
        fallTimer = 0f;
        lockResetCount = 0;

        UpdateGhostPiece();

        if (uiManager != null)
        {
            TetrominoData nextData = spawnManager.PeekNextTetromino();
            uiManager.UpdateNextPiecePreview(nextData);
        }
    }

    /// <summary>
    /// Move a peça ativa 
    /// </summary>
    private void MoveTetromino(Vector2Int direction)
    {
        if (activeTetromino == null) return;

        bool moved = activeTetromino.Move(direction);

        if (moved)
        {
            AudioManager.Instance?.PlaySFX("Move");

            if (direction.x != 0)
                ResetLockTimer();

            UpdateGhostPiece();
        }
    }

    /// <summary>
    /// Rotaciona a peça 
    /// </summary>
    private void RotateTetromino(int direction)
    {
        if (activeTetromino == null) return;

        bool rotated = activeTetromino.Rotate(direction);

        if (rotated)
        {
            AudioManager.Instance?.PlaySFX("Rotate");

            ResetLockTimer();
            UpdateGhostPiece();
        }
    }

    /// <summary>
    /// Queda rápida
    /// </summary>
    private void SoftDrop()
    {
        if (activeTetromino == null) return;

        fallTimer += Time.deltaTime * softDropMultiplier;
    }

    /// <summary>
    /// Queda instantânea
    /// </summary>
    private void HardDrop()
    {
        if (activeTetromino == null) return;
        if (activeTetromino.position.y >= 18) return;

        int cellsDropped = 0;

        while (activeTetromino.Move(Vector2Int.down))
            cellsDropped++;

        if (vfxManager != null && cellsDropped > 0)
        {
            Vector3 dropPosition = activeTetromino.transform.position;
            vfxManager.PlayHardDropEffect(dropPosition);
        }

        // pontos extras por hard drop
        score += cellsDropped * 2;
        LockTetromino();
    }

    /// <summary>
    /// Queda automática
    /// </summary>
    private void Fall()
    {
        if (activeTetromino == null) return;

        bool moved = activeTetromino.Move(Vector2Int.down);

        if (!moved)
        {
            if (activeTetromino.position.y >= 18) // linha 18+ é zona de spawn 
            {
                GameOver();
                return;
            }

            // Não pode cair mais, inicia lock delay
            if (!isLocking)
            {
                isLocking = true;
                lockTimer = 0f;
            }
        }
        else
        {
            ResetLockTimer();
        }
    }

    /// <summary>
    /// Fixa peça no grid
    /// </summary>
    private void LockTetromino()
    {
        if (activeTetromino == null) return;

        AudioManager.Instance?.PlaySFX("Drop");

        if (vfxManager != null)
        {
            Vector3 centerPosition = activeTetromino.transform.position;
            Color pieceColor = activeTetromino.data.material.color;
            vfxManager.PlayPieceLockEffect(centerPosition, pieceColor);
        }

        activeTetromino.LockToGrid();
        activeTetromino = null;

        if (ghostTetromino != null)
        {
            Destroy(ghostTetromino.gameObject);
            ghostTetromino = null;
        }

        int lines = ClearLines();

        if (lines > 0)
        {
            UpdateScore(lines);
            combo++;
        }
        else
        {
            combo = 0;
        }

        SpawnNewTetromino();
    }

    /// <summary>
    /// Limpa linhas completas
    /// </summary>
    private int ClearLines()
    {
        int linesCleared = 0;
        List<int> clearedLines = new List<int>();

        for (int y = grid.Height - 1; y >= 0; y--) 
        { 
            if (grid.IsLineComplete(y))
            {
                clearedLines.Add(y);

                if (vfxManager != null)
                    vfxManager.PlayLineClearEffect(y);

                grid.ClearLine(y); 
                linesCleared++;
                y++; // verifica a mesma linha novamente (pois as peças desceram)
            }
        }

        if (clearedLines.Count >= 2 && vfxManager != null)
            vfxManager.PlayMultiLineClearEffect(clearedLines.ToArray());

        if (linesCleared > 0)
            if (linesCleared >= 4)
                AudioManager.Instance?.PlaySFX("Tetris");
            else
                AudioManager.Instance?.PlaySFX("LineClear");

        return linesCleared;
    }

    /// <summary>
    /// Atualiza pontuação
    /// </summary>
    private void UpdateScore(int lines)
    {
        this.linesCleared += lines;

        int points = 0;
        switch (lines)
        {
            case 1: points = 100; break;
            case 2: points = 300; break;
            case 3: points = 500; break;
            case 4: points = 800; break; // Tetris!
        }

        // Multiplação por nivel
        points *= level;

        // Bônus de combo
        if (combo > 1) points += 50 * combo * level;

        score += points;

        // Aumenta nível a cada 10 linhas
        int newLevel = (this.linesCleared / 10) + 1;
        if (newLevel > level)
        {
            level = newLevel;
            currentFallSpeed *= fallSpeedMultiplier;

            AudioManager.Instance?.PlaySFX("LevelUp");
        }

        UpdateUI();
    }

    /// <summary>
    /// Sistema de Hold (guardar peça)
    /// </summary>
    private void HoldTetromino()
    {
        if (activeTetromino == null | !canHold) return;
        if (activeTetromino.position.y >= 18) return;

        canHold = false;
        TetrominoData currentData = activeTetromino.data;
        Vector2Int currentPosition = activeTetromino.position;
        int currentRotation = activeTetromino.rotationIndex;

        if (heldTetrominoData == null)
        {
            heldTetrominoData = currentData;

            Destroy(activeTetromino.gameObject);
            if (ghostTetromino != null) 
                Destroy(ghostTetromino.gameObject);

            activeTetromino = null;
            ghostTetromino = null;

            SpawnNewTetromino();
        }
        else
        {
            TetrominoData temp = heldTetrominoData;
            heldTetrominoData = currentData;

            if (activeTetromino.blocks != null)
                foreach (Block block in activeTetromino.blocks)
                    if (block != null)
                        Destroy(block.gameObject);

            activeTetromino.data = temp;
            activeTetromino.position = currentPosition;
            activeTetromino.rotationIndex = currentRotation;

            activeTetromino.blocks = new Block[temp.cells.Length];
            for (int i = 0; i < temp.cells.Length; i++)
            {
                Block block = Instantiate(spawnManager.blockPrefab, activeTetromino.transform);
                block.SetMaterial(temp.material);
                activeTetromino.blocks[i] = block;
            }

            activeTetromino.UpdateBlockPositions();

            // Verifica se a posição é valida
            if (!activeTetromino.TestPosition(activeTetromino.position, activeTetromino.rotationIndex))
            {
                activeTetromino.position = temp.spawnPosition;
                activeTetromino.rotationIndex = 0;
                activeTetromino.UpdateBlockPositions();

                if (!activeTetromino.TestPosition(activeTetromino.position, activeTetromino.rotationIndex))
                {
                    GameOver();
                    return;
                }
            }

            UpdateGhostPiece();
        }

        if (uiManager != null)
            uiManager.UpdateHoldPiecePreview(heldTetrominoData);

        isLocking = false;
        lockTimer = 0f;
        fallTimer = 0f;
        lockResetCount = 0;
    }

    /// <summary>
    /// Atualiza a sombra (onde vai cair)
    /// </summary>
    private void UpdateGhostPiece()
    {
        if (activeTetromino == null) return;

        if (ghostTetromino != null) 
            Destroy(ghostTetromino.gameObject);

        // Cria novo ghost
        GameObject ghostObj = new GameObject("GhostPiece");
        ghostTetromino = ghostObj.AddComponent<Tetromino>();

        Block ghostBlockPrefab = Instantiate(spawnManager.blockPrefab);
        ghostTetromino.Initialize(activeTetromino.data, grid, ghostBlockPrefab);

        // Posiciona na mesma posição/rotação da peça ativa
        ghostTetromino.position = activeTetromino.position;
        ghostTetromino.rotationIndex = activeTetromino.rotationIndex;

        // Desce até o fim
        while (ghostTetromino.Move(Vector2Int.down)) { }

        // Deixa semi-transparente
        foreach(Transform child in ghostTetromino.transform)
        {
            Block block = child.GetComponent<Block>();
            if (block != null)
                if (ghostMaterial != null)
                    block.SetMaterial(ghostMaterial);
                else
                    block.SetTransparency(0.3f);
        }

        Destroy(ghostBlockPrefab.gameObject);
    }

    private void ResetLockTimer()
    {
        if (lockResetCount < maxLockResets)
        {
            isLocking = false;
            lockTimer = 0f;
            lockResetCount++;
        }
    }

    private void TogglePause()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
            AudioManager.Instance?.ToggleMusicPause(true);
            if (uiManager != null) uiManager.ShowPausePanel(true);
        }
        else if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
            AudioManager.Instance?.ToggleMusicPause(false);
            if (uiManager != null) uiManager.ShowPausePanel(false);
        }
    }

    private void GameOver()
    {
        currentState = GameState.GameOver;
        AudioManager.Instance?.ToggleMusicPause(true);
        AudioManager.Instance?.PlaySFX("GameOver");
        if (uiManager != null) uiManager.ShowGameOverPanel(score);
    }

    public void ResetGameState()
    {
        AudioManager.Instance?.ToggleMusicPause(false);
        grid.ClearGrid();

        // Reseta variáveis
        heldTetrominoData = null;
        score = 0;
        level = 1;
        linesCleared = 0;
        combo = 0;
        currentFallSpeed = initialFallSpeed;
        currentState = GameState.Playing;
        Time.timeScale = 1f;

        // Destroi peças ativas
        if (activeTetromino != null) Destroy(activeTetromino.gameObject);
        if (ghostTetromino != null) Destroy(ghostTetromino.gameObject);

        if (uiManager != null)
        {
            uiManager.HideGameOverPanel();
            uiManager.ShowPausePanel(false);
            uiManager.UpdateHoldPiecePreview(null);
            UpdateUI();
        }
    }

    private void RestartGame()
    {
        if (currentState != GameState.GameOver && currentState != GameState.Paused) return;

        ResetGameState();
        SpawnNewTetromino();
    }

    /// <summary>
    /// Atualiza UI
    /// </summary>
    private void UpdateUI()
    {
        if (uiManager == null) return;

        uiManager.UpdateScore(score);
        uiManager.UpdateLevel(level);
        uiManager.UpdateLines(linesCleared);
    }
}
