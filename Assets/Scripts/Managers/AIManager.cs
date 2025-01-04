using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField, Header("Settings")] private int maxY = 6;
    [SerializeField] private int totalColumns = 3;
    [SerializeField] private float additionalValue = 10;

    [SerializeField, Header("References")] private List<Tower> currentAiTowers;
    [SerializeField] private List<Tower> currentPlayerTowers;

    [SerializeField, Header("Debug")] private List<float> columnsWeight;

    private List<float> currentAiTowersLife;
    private List<float> currentPlayerTowersLife;

    private List<Transform> currentAiTowersTransforms;

    private List<IEffect> columnEffects;

    private EffectManager effectManager;
    private GridManager gridManager;

    private float proximityThreat;

    //isEnemy true = IA
    private void Start()
    {
        StartCoroutine(TestCoroutine());
    }

    private void Initialize()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManager.gridManager;

        InitializeColumnsWeight();
        InitializeTowersTransforms();
        
        AdjustWeightLowLifeTower(true);
        AdjustWeightLowLifeTower(false);

        for (int columnIndex = 0; columnIndex < totalColumns; columnIndex++)
        {
            Column column = Column.left;
            
            switch (columnIndex)
            {
                case 0 :
                    column = Column.left;
                    break;
                case 1 :
                    column = Column.middle;
                    break;
                case 2 :
                    column = Column.right;
                    break;
            }
            
            EnemyInColumn(columnIndex, column);
        }

        AdjustWeightConditionalEffectComplete();
    }

    private void InitializeColumnsWeight()
    {
        columnsWeight = new List<float>(totalColumns);

        for (int i = 0; i < totalColumns; i++)
        {
            columnsWeight.Add(0);
        }
    }

    private void InitializeTowersTransforms()
    {
        currentAiTowersTransforms = new List<Transform>();

        for (int i = 0; i < totalColumns; i++)
        {
            currentAiTowersTransforms.Add(currentAiTowers[i].transform);
        }
    }

    private void UpdateTowersLife()
    {
        currentAiTowersLife = new List<float>();
        currentPlayerTowersLife = new List<float>();

        for (int i = 0; i < totalColumns; i++)
        {
            currentAiTowersLife.Add(currentAiTowers[i].currentLife);
            currentPlayerTowersLife.Add(currentPlayerTowers[i].currentLife);
        }
    }

    private int GetLowLifeTowerIndex(bool isAi)
    {
        UpdateTowersLife();

        List<float> currentTowersLife = isAi ? currentAiTowersLife : currentPlayerTowersLife;

        if (currentTowersLife == null || currentTowersLife.Count == 0)
        {
            Debug.LogError("La liste des vies des tours de l'IA est vide ou nulle");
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

    private void AdjustWeightLowLifeTower(bool isAi)
    {
        int towerIndex = GetLowLifeTowerIndex(isAi);

        if (towerIndex < 0)
        {
            Debug.LogWarning("Impossible de trouver une tour avec le moins de PV pour l'IA");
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

    private void EnemyInColumn(int columnIndex, Column column)
    {
        if (ColumnIsRevealed(columnIndex))
        {
            return;
        }

        bool containsEnemies = gridManager.UnitsInCol(column) > 0;

        if (!containsEnemies)
        {
            Debug.Log($"La colonne {columnIndex} ne contient pas d'ennemis");
            return;
        }

        AddColumnsWeightValue(additionalValue, columnIndex);
    }

    private bool IsConditionalEffect(int columnIndex)
    {
        columnEffects = effectManager.columnEffects;

        if (!columnEffects[columnIndex].IsConditional())
        {
            return false;
        }

        return true;
    }

    private bool ConditionalEffectIsCompleted(int columnIndex)
    {
        columnEffects = effectManager.columnEffects;

        if (!columnEffects[columnIndex].IsComplete(null, null)) //rajouter condition pour dire complété ou non
        {
            return false;
        }

        return true;
    }

    private bool ConditionalEffectCompleteByAi(int columnIndex, bool isWinByAi)
    {
        if (ConditionalEffectIsCompleted(columnIndex) && !isWinByAi)
        {
            return false;
        }

        return true;
    }

    private void AdjustWeightConditionalEffectComplete()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            if (!IsConditionalEffect(i))
            {
                Debug.Log($"La colonne {columnEffects[i]} n'a pas un effet conditionnel");
                return;
            }

            if (!ConditionalEffectIsCompleted(i))
            {
                Debug.Log(
                    $"La colonne {columnEffects[i]} a gagné des points puisque son effet est conditionnel mais pas complété");
                AddColumnsWeightValue(additionalValue, i);
            }
            else if
                (ConditionalEffectCompleteByAi(i,
                    true)) //modifier l'emplacement du bool dans la condition pour dire obtenu par l'IA ou non
            {
                Debug.Log(
                    $"La colonne {columnEffects[i]} a gagné des points puisque son effet est condtionnel et complété par l'IA");
                AddColumnsWeightValue(additionalValue, i);
            }
            else
            {
                Debug.Log(
                    $"La colonne {columnEffects[i]} a perdu des points puisque son effet est condtionnel mais complété par le joueur");
                RemoveColumnsWeightValue(additionalValue, i);
            }
        }
    }

    private void AddColumnsWeightValue(float value, int index)
    {
        columnsWeight[index] += value;
    }

    private void RemoveColumnsWeightValue(float value, int index)
    {
        columnsWeight[index] -= value;
    }

    private IEnumerator TestCoroutine()
    {
        yield return new WaitForSeconds(12f);
        Initialize();
    }
}