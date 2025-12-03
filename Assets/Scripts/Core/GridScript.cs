using UnityEngine;

public class Grid : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;
    [SerializeField] private Vector3 gridOffset = new Vector3(-5f, -10f, 0f);

    private Transform[,] grid;

    public int Width => width;
    public int Height => height;

    private void Awake()
    {
        grid = new Transform[width, height];
    }

    /// <summary>
    /// Converte posição world para coordenadas do grid
    /// </summary>
    public Vector2Int WorldToGridPosition(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt(worldPosition.x - gridOffset.x);
        int y = Mathf.RoundToInt(worldPosition.y - gridOffset.y);
        return new Vector2Int(x, y);
    }

    /// <summary>
    /// Converte coordenadas do grid para posição world
    /// </summary>
    public Vector3 GridToWorldPosition(int x, int y)
    {
        return new Vector3(x + gridOffset.x, y + gridOffset.y, 0);
    }

    /// <summary>
    /// Verifica se posição está dentro dos limites
    /// </summary>
    public bool IsInsideBounds(Vector2Int position)
    {
        return position.x >= 0 && position.x < width && position.y >= 0 && position.y < height;
    }

    /// <summary>
    /// Verifica se a célula está ocupada
    /// </summary>
    public bool IsOccupied(int x, int y)
    {
        if (!IsInsideBounds(new Vector2Int(x, y)))
            return true; // Fora dos limites = ocupado
        return grid[x, y] != null;
    }

    /// <summary>
    /// Adiciona bloco ao grid
    /// </summary>
    public void AddToGrid(Transform block, Vector2Int position)
    {
        if (IsInsideBounds(position))
            grid[position.x, position.y] = block;
    }

    /// <summary>
    /// Remove bloco do grid
    /// </summary>
    public void RemoveFromGrid(Vector2Int position)
    {
        if (IsInsideBounds(position))
            grid[position.x, position.y] = null;
    }

    /// <summary>
    /// Verifica se uma linha está completa
    /// </summary>
    public bool IsLineComplete(int y)
    {
        for (int x = 0; x < width; x++)
            if (grid[x, y] == null) return false;
        return true;
    }

    /// <summary>
    /// Limpa uma linha e desce as de cima
    /// </summary>
    public void ClearLine(int y)
    {
        // Destroi os blocos da linha
        for (int x = 0; x < width; x++) 
            if (grid[x, y] != null)
            {
                Destroy(grid[x, y].gameObject);
                grid[x, y] = null;
            }

        // Desce todas as linhas acima
        for (int row = y+1; row < height; row++) 
            for (int x = 0; x < width; x++) 
                if (grid[x, row] != null)
                {
                    grid[x, row - 1] = grid[x, row];
                    grid[x, row] = null;

                    grid[x, row - 1].position += Vector3.down; // move visualmente
                }
    }

    /// <summary>
    /// Limpa todo o grid
    /// </summary>
    public void ClearGrid()
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (grid[x, y] != null)
                {
                    Destroy(grid[x, y].gameObject);
                    grid[x, y] = null;
                }
    }

    /// <summary>
    /// Debug: Desenha grid na Scene View
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;

        for (int x = 0; x <= width; x++)
        {
            Vector3 start = GridToWorldPosition(x, 0) + Vector3.left * 0.5f;
            Vector3 end = GridToWorldPosition(x, height) + Vector3.left * 0.5f;
            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 start = GridToWorldPosition(0, y) + Vector3.down* 0.5f;
            Vector3 end = GridToWorldPosition(width, y) + Vector3.down* 0.5f;
            Gizmos.DrawLine(start, end);
        }
    }
}
