using TMPro;
using UnityEngine;


public class UIManager : MonoBehaviour
{
    [Header("Refêrencias")]
    [SerializeField] private GameManager gameManager;

    [Header("HUD Elements")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI linesText;

    [Header("Preview Cameras & Positions")]
    [SerializeField] private Transform nextPieceSpawnPoint;
    [SerializeField] private Transform holdPieceSpawnPoint;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Preview Settings")]
    [SerializeField] private Block blockPrefab;
    [SerializeField] private float previewScale = 0.5f;

    [Header("Game Over Buttons")]
    [SerializeField] private GameObject gameOverMenuButton;

    private GameObject currentNextPreview;
    private GameObject currentHoldPreview;

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    /// <summary>
    /// Atualiza display de pontuação
    /// </summary>
    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"SCORE\n{score:N0}";
    }

    /// <summary>
    /// Atualiza display de nível
    /// </summary>
    public void UpdateLevel(int level)
    {
        if (levelText != null)
            levelText.text = $"LEVEL\n{level}";
    }

    /// <summary>
    /// Atualiza display de linhas
    /// </summary>
    public void UpdateLines(int lines)
    {
        if (linesText != null)
            linesText.text = $"LINES\n{lines}";
    }

    /// <summary>
    /// Mostra preview da próxima peça
    /// </summary>
    public void UpdateNextPiecePreview(TetrominoData data)
    {
        if (currentNextPreview != null)
            Destroy(currentNextPreview);

        if (data == null || nextPieceSpawnPoint == null) return;

        currentNextPreview = CreatePreview(data, nextPieceSpawnPoint, "PreviewNext");
    }

    /// <summary>
    /// Mostra preview da peça em hold
    /// </summary>
    public void UpdateHoldPiecePreview(TetrominoData data)
    {
        if (currentHoldPreview != null)
            Destroy(currentHoldPreview);

        if (data == null ||  holdPieceSpawnPoint == null) return;

        currentHoldPreview = CreatePreview(data, holdPieceSpawnPoint, "PreviewHold");
    } 

    /// <summary>
    /// Cria preview visual de uma peça
    /// </summary>
    private GameObject CreatePreview(TetrominoData data, Transform spawnPoint, string layerName)
    {
        GameObject preview = new GameObject($"Preview_{data.type}");
        preview.transform.position = spawnPoint.position;
        preview.transform.localScale = Vector3.one * previewScale;

        int layer = LayerMask.NameToLayer(layerName);
        preview.layer = layer;

        // Cria blocos da peça 
        foreach (Vector2Int cell in data.cells)
        {
            Block block = Instantiate(blockPrefab, preview.transform);
            block.SetMaterial(data.material);
            block.transform.localPosition = new Vector3(cell.x, cell.y, 0);
            block.gameObject.layer = layer;
        }

        return preview;
    }

    /// <summary>
    /// Mostra/Esconde painel de pause
    /// </summary>
    public void ShowPausePanel(bool show)
    {
        if (pausePanel != null)
            pausePanel.SetActive(show);
    }

    /// <summary>
    /// Mostra painel de game over
    /// </summary>
    public void ShowGameOverPanel(int finalScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            if (finalScoreText != null)
                finalScoreText.text = $"FINAL SCORE: {finalScore:N0}";
        }
    }

    /// <summary>
    /// Esconde painel de game over
    /// </summary>
    public void HideGameOverPanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void OnMainMenuButton()
    {
        gameManager.ResetGameState();
        gameManager.currentState = GameState.Menu;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }
}
