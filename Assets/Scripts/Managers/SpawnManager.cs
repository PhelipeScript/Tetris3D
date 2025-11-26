using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] public Block blockPrefab;
    [SerializeField] private Grid grid;
    [SerializeField] private Transform spawnParent;

    [Header("Dados das Peças")]
    [SerializeField] private TetrominoData[] allTetrominos;

    // Sistema de bag para distribuição justa (7-bag system)
    private List<TetrominoData> currentBag = new List<TetrominoData>();
    private List<TetrominoData> nextBag = new List<TetrominoData>();

    private void Start()
    {
        FillBag(currentBag);
        FillBag(nextBag);
    }

    /// <summary>
    /// Spawna nova peça
    /// </summary>
    public Tetromino SpawnTetromino()
    {
        TetrominoData data = GetNextTetromino();

        GameObject tetrominoObj = new GameObject($"Tetromino_{data.type}");
        tetrominoObj.transform.SetParent(spawnParent);

        Tetromino tetromino = tetrominoObj.AddComponent<Tetromino>();
        tetromino.Initialize(data, grid, blockPrefab);

        return tetromino;
    }

    /// <summary>
    /// Pega próxima peça do bag system
    /// </summary>
    private TetrominoData GetNextTetromino()
    {
        if (currentBag.Count == 0)
        {
            currentBag = new List<TetrominoData>(nextBag);
            FillBag(nextBag);
        }

        TetrominoData data = currentBag[0];
        currentBag.RemoveAt(0);
        return data;
    }

    /// <summary>
    /// Preenche bag com todas as 7 peças em ordem aleatória
    /// </summary>
    private void FillBag(List<TetrominoData> bag)
    {
        bag.Clear();
        bag.AddRange(allTetrominos);

        for (int i = bag.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i+1);
            TetrominoData temp = bag[i];
            bag[i] = bag[randomIndex];
            bag[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Retorna preview da próxima peça (sem remover do bag)
    /// </summary>
    public TetrominoData PeekNextTetromino()
    {
        return currentBag.Count > 0 ? currentBag[0] : nextBag[0];
    }
}
