using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField] private int maxY = 6;
    [SerializeField] private int smallColumnNumber = 2;
    [SerializeField] private int totalBigColumns = 3;
    [SerializeField] private int additionalValue = 10;

    [SerializeField] private List<Tower> currentAiTowers;
    [SerializeField] private List<Tower> currentPlayerTowers;

    private List<float> currentAiTowersLife;
    private List<float> currentPlayerTowersLife;

    [SerializeField] private List<int> columnsWeight;
    
    private EffectManager effectManager;
    private GridManagerV2 gridManager;

    private void Start()
    {
        StartCoroutine(TestCoroutine());
    }

    private void Initialize()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManagerV2.instance;
        
        InitializeColumnsWeight();
        AdjustColumnWeightAiTowersLowLife();
        AdjustColumnWeightPlayerTowersLowLife();
        EnemyInColumn(0);
        EnemyInColumn(1);
        EnemyInColumn(2);
    }

    private void InitializeColumnsWeight()
    {
        columnsWeight = new List<int>(totalBigColumns);

        for (int i = 0; i < totalBigColumns; i++)
        {
            columnsWeight.Add(0);
        }
    }

    private void UpdateTowersLife()
    {
        currentAiTowersLife = new List<float>();
        currentPlayerTowersLife = new List<float>();

        for (int i = 0; i < 3; i++)
        {
            currentAiTowersLife.Add(currentAiTowers[i].currentLife);
            currentPlayerTowersLife.Add(currentPlayerTowers[i].currentLife);
        }
    }

    private int GetIndexAiTowerLowLife()
    {
        UpdateTowersLife();
        if (currentAiTowersLife == null || currentAiTowersLife.Count == 0)
        {
            Debug.LogError("La liste des vies des tours de l'IA est vide ou nulle");
            return -1;
        }

        int minIndex = 0;
        float minLife = currentAiTowersLife[0];

        for (int i = 1; i < currentAiTowersLife.Count; i++)
        {
            if (currentAiTowersLife[i] < minLife)
            {
                minLife = currentAiTowersLife[i];
                minIndex = i;
            }
        }

        return minIndex;
    }

    private int GetIndexPlayerTowerLowLife()
    {
        UpdateTowersLife();
        if (currentPlayerTowersLife == null || currentPlayerTowersLife.Count == 0)
        {
            Debug.LogError("La liste des vies des tours du Joueur est vide ou nulle");
            return -1;
        }

        int minIndex = 0;
        float minLife = currentPlayerTowersLife[0];

        for (int i = 1; i < currentPlayerTowersLife.Count; i++)
        {
            if (currentPlayerTowersLife[i] < minLife)
            {
                minLife = currentPlayerTowersLife[i];
                minIndex = i;
            }
        }

        return minIndex;
    }

    private void AdjustColumnWeightAiTowersLowLife()
    {
        int towerIndex = GetIndexAiTowerLowLife();
        if (towerIndex < 0)
        {
            Debug.LogWarning("Impossible de trouver une tour avec le moins de PV pour l'IA");
            return;
        }

        AddColumnsWeightValue(additionalValue, towerIndex);
    }

    private void AdjustColumnWeightPlayerTowersLowLife()
    {
        int towerIndex = GetIndexPlayerTowerLowLife();
        if (towerIndex < 0)
        {
            Debug.LogWarning("Impossible de trouver une tour avec le moins de PV pour le Joueur");
            return;
        }

        AddColumnsWeightValue(additionalValue, towerIndex);
    }

    private bool ColumnIsRevealed(int columnIndex)
    {
        bool isRevealed = effectManager.IsColumnRevealed(columnIndex);

        if (!isRevealed)
        {
            return false;
        }

        return true;
    }

    private void EnemyInColumn(int columnIndex)
    {
        if (!ColumnIsRevealed(columnIndex))
        {
            return;
        }

        bool containsEnemies = gridManager.DoesColumnContainEnemies(columnIndex);

        if (!containsEnemies)
        {
            Debug.Log($"La colonne {columnIndex} ne contient pas d'ennemis");
            return;
        }

        AddColumnsWeightValue(additionalValue, columnIndex);
    }


    private void AddColumnsWeightValue(int value, int index)
    {
        columnsWeight[index] += value;
    }

    private IEnumerator TestCoroutine()
    {
        yield return new WaitForSeconds(5f);
        Initialize();
    }
}