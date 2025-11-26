using UnityEngine;

[CreateAssetMenu(fileName = "TetrominoData", menuName = "Tetris/Tetromino Data")]
public class TetrominoData : ScriptableObject
{
    [Header("Identificação")]
    public TetrominoType type;
    public Material material;

    [Header("Forma")]
    [Tooltip("Posições dos blocos relativas ao centro (0,0)")]
    public Vector2Int[] cells;

    [Header("Spawn")]
    public Vector2Int spawnPosition = new Vector2Int(4, 19);
}
