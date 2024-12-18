using System.Collections.Generic;
using UnityEngine;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField] private int maxY = 6;
    [SerializeField] private int smallColumnNumber = 2;
    [SerializeField] private int totalBigColumns = 3;

    [SerializeField] private List<Tower> currentTowers;

    private List<float> currentTowersLife;
    private List<int> columnsWeight;

    private Dictionary<int, List<Vector2Int>> grid = new Dictionary<int, List<Vector2Int>>();

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        GetTowersLife();
        InitializeGrid();
        InitializeColumnsWeight();
        PrintGrid();
    }

    private void InitializeColumnsWeight()
    {
        columnsWeight = new List<int>(totalBigColumns);

        for (int i = 0; i < totalBigColumns; i++)
        {
            columnsWeight.Add(0);
        }
    }

    private void GetTowersLife()
    {
        currentTowersLife = new List<float>();

        for (int i = 0; i < currentTowers.Count; i++)
        {
            currentTowersLife.Add(currentTowers[i].currentLife);
        }
    }

    private void InitializeGrid()
    {
        for (int bigColumn = 0; bigColumn < totalBigColumns; bigColumn++)
        {
            grid[bigColumn] = new List<Vector2Int>();

            int startX = bigColumn * smallColumnNumber;
            int endX = startX + smallColumnNumber;

            for (int x = startX; x < endX; x++)
            {
                for (int y = 0; y < maxY; y++)
                {
                    grid[bigColumn].Add(new Vector2Int(x, y));
                }
            }
        }
    }

    private void PrintGrid()
    {
        foreach (var bigColumn in grid)
        {
            Debug.Log($"Grande Colonne {bigColumn.Key}:");
            foreach (var position in bigColumn.Value)
            {
                Debug.Log($"Position: {position}");
            }
        }
    }

    private void AddColumnsWeightValue(int value, int index)
    {
        columnsWeight[index] += value;
    }
    
    private int GetIndexOfTowerWithLeastLife()
    {
        if (currentTowersLife == null || currentTowersLife.Count == 0)
        {
            Debug.LogError("La liste des vies des tours est vide ou nulle !");
            return -1;
        }

        int minIndex = 0;
        float minLife = currentTowersLife[0];

        for (int i = 1; i < currentTowersLife.Count; i++)
        {
            if (currentTowersLife[i] < minLife)
            {
                minLife = currentTowersLife[i];
                minIndex = i;
            }
        }

        return minIndex;
    }
    
    public void AdjustColumnWeightToTowerWithLeastLife()
    {
        int towerIndex = GetIndexOfTowerWithLeastLife();
        if (towerIndex <= 0)
        {
            Debug.LogWarning("Impossible de trouver une tour avec le moins de PV.");
            return;
        }

        AddColumnsWeightValue(10, towerIndex); 
    }

    public List<Vector2Int> GetPositionsInBigColumn(int bigColumnIndex)
    {
        if (grid.ContainsKey(bigColumnIndex))
        {
            return grid[bigColumnIndex];
        }

        return null;
    }
}