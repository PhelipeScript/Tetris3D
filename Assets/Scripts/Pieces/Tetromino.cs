using System.Collections;
using UnityEngine;

public class Tetromino : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Block blockPrefab;

    [Header("Dados")]
    public TetrominoData data;
    public Vector2Int position;
    public int rotationIndex = 0;

    public Block[] blocks;
    private Grid grid;

    public void Initialize(TetrominoData tetrominoData, Grid gridReference, Block prefab)
    {
        data = tetrominoData;
        grid = gridReference;
        blockPrefab = prefab;
        position = data.spawnPosition;
        rotationIndex = 0;

        CreateBlocks();
        UpdateBlockPositions();
    }

    private void CreateBlocks()
    {
        blocks = new Block[data.cells.Length];

        for (int i = 0; i < data.cells.Length; i++)
        {
            Block block = Instantiate(blockPrefab, transform);
            block.SetMaterial(data.material);
            blocks[i] = block;
        }
    }

    /// <summary>
    /// Atualiza posições visuais dos blocos
    /// </summary>
    public void UpdateBlockPositions()
    {
        for (int i = 0; i < blocks.Length;i++)
        {
            Vector2Int cellPosition = GetCellPosition(i);
            Vector3 worldPos = grid.GridToWorldPosition(cellPosition.x, cellPosition.y);
            blocks[i].transform.position = worldPos;
        }
    }

    /// <summary>
    /// Calcula posição de uma célula considerando rotação
    /// </summary>
    public Vector2Int GetCellPosition(int index)
    {
        Vector2Int cell = data.cells[index];

        // aplica a rotação (0º, 90º, 180º, 270º)
        for (int i = 0; i < rotationIndex; i++)
        {
            // (x, y) -> (y, -x) horária
            int temp = cell.x;
            cell.x = cell.y;
            cell.y = -temp;
        }
        return position + cell;
    }

    /// <summary>
    /// Testa se a peça pode ocupar determinada posição/rotação
    /// </summary>
    public bool TestPosition(Vector2Int newPosition, int newRotation)
    {
        int oldRotation = rotationIndex;
        Vector2Int oldPosition = position;

        position = newPosition;
        rotationIndex = newRotation;

        // testa cada célula
        bool isValid = true;
        for (int i = 0; i < data.cells.Length; i++)
        {
            Vector2Int cellPos = GetCellPosition(i);
            if (grid.IsOccupied(cellPos.x, cellPos.y))
            {
                isValid = false;
                break;
            }
        }

        // restaura original
        position = oldPosition;
        rotationIndex = oldRotation;
        return isValid;
    }

    /// <summary>
    /// Movimenta a peça
    /// </summary>
    public bool Move(Vector2Int direction)
    {
        Vector2Int newPosition = position + direction;
        
        if (TestPosition(newPosition, rotationIndex))
        {
            position = newPosition;
            UpdateBlockPositions();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Rotaciona a peça
    /// </summary>
    public bool Rotate(int direction)
    {
        int newRotation = (rotationIndex + direction + 4) % 4;

        if (TestPosition(position, newRotation))
        {
            rotationIndex = newRotation;
            UpdateBlockPositions();

            // Pequeno efeito de "bounce" visual
            StartCoroutine(RotationFeedback());

            return true;
        }

        return false;
    }

    /// <summary>
    /// Feedback visual de rotação
    /// </summary>
    private IEnumerator RotationFeedback()
    {
        float duration = 0.1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float scale = 1f + Mathf.Sin((elapsed / duration) * Mathf.PI) * 0.1f;
            transform.localScale = Vector3.one * scale;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    /// <summary>
    /// Fixa a peça no grid
    /// </summary>
    public void LockToGrid()
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            Vector2Int cellPos = GetCellPosition(i);
            grid.AddToGrid(blocks[i].transform, cellPos);
            blocks[i].transform.SetParent(null);
        }

        Destroy(gameObject);
    }
}
