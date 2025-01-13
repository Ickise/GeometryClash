using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField, Header("Settings")] private int totalColumns = 3;

    [SerializeField] private int maxNumberOfUnits = 5;

    [SerializeField, Tooltip("Temps de décision minimum pour envoyer l'escouade")]
    private float minDecisionTimeToDeployment = 0.1f;

    [SerializeField, Tooltip("Temps de décision maximum pour envoyer l'escouade")]
    private float maxDecisionTimeToDeployment = 3f;

    [SerializeField, Tooltip("Temps de décision minimum pour relancer le phase de choix de la colonne")]
    private float minDecisionTimeToChooseNewColumn = 0.1f;

    [SerializeField, Tooltip("Temps de décision maximum pour relancer le phase de choix de la colonne")]
    private float maxDecisionTimeToChooseNewColumn = 3f;

    [SerializeField, Header("References")] private List<Tower> currentAiTowers;
    [SerializeField] private List<Tower> currentPlayerTowers;

    [SerializeField] private List<Line> lines;

    [SerializeField] private ChooseAiProfile chooseAiProfile;

    [SerializeField, Header("Debug")] private List<float> columnsWeight;

    [SerializeField] private List<float> currentAiTowersLife;
    [SerializeField] private List<float> currentPlayerTowersLife;

    private List<Transform> currentAiTowersTransforms;

    private EffectManager effectManager;
    private GridManager gridManager;
    private InkManager inkManager;

    private float proximityThreatPlayer = 0f;
    private float proximityThreatAI = 0f;
    private float decisionTimeToDeployment = 0f;
    private float decisionTimeToChooseNewColumn = 0f;
    private float choosenWeight = 0f;
    private float playerUnitMultiplicatorValue;
    private float aiUnitMultiplicatorValue;

    private Column choosenColumn;

    private AIProfileData aIProfileData;

    private DeckData deckData;

    private void Start()
    {
        StartCoroutine(StartPhases());
    }

    private void Initialize()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManager.gridManager;
        inkManager = InkManager.instance;
        aIProfileData = chooseAiProfile.GetDrop();
        deckData = chooseAiProfile.GetDeck(aIProfileData);
        playerUnitMultiplicatorValue = aIProfileData.playerUnitMultiplicatorModifier;
        aiUnitMultiplicatorValue = aIProfileData.aiUnitMultiplicatorModifier;
        InitializeColumnsWeight();
        InitializeTowersTransforms();

        CalculPhase();
    }

    private void CalculPhase()
    {
        AdjustWeightLowLifeTower(true);
        AdjustWeightLowLifeTower(false);

        AdjustWeightEnemyInColumn();

        AdjustWeightConditionalEffectComplete();

        AdjustWeightProximityThreatPlayer();

        AdjustWeightProximityThreatAI();

        AdjustWeightEnemyNumberInColumn();
        AdjustWeightAllyNumberInColumn();

        choosenColumn = SwitchColumn(ChooseColumn());

        decisionTimeToDeployment = Random.Range(minDecisionTimeToDeployment, maxDecisionTimeToDeployment);

        decisionTimeToChooseNewColumn =
            Random.Range(minDecisionTimeToChooseNewColumn, maxDecisionTimeToChooseNewColumn);
        ExecuteDeploymentPhase();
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

    private Column SwitchColumn(int columnIndex)
    {
        Column column = Column.left;

        switch (columnIndex)
        {
            case 0:
                column = Column.left;
                break;
            case 1:
                column = Column.middle;
                break;
            case 2:
                column = Column.right;
                break;
        }

        return column;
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

        int minIndex = -1;
        float minLife = float.MaxValue;

        for (int i = 0; i < currentTowersLife.Count; i++)
        {
            switch (aIProfileData.aiBehaviorProfile)
            {
                case AIBehavior.Defensive:
                    if (isAi && currentTowersLife[i] <= 0)
                    {
                        continue;
                    }

                    break;

                case AIBehavior.Offensive:
                    if (!isAi && currentTowersLife[i] <= 0)
                    {
                        continue;
                    }

                    break;
            }

            if (currentTowersLife[i] < minLife)
            {
                minLife = currentTowersLife[i];
                minIndex = i;
            }

            if (currentTowersLife[i] == minLife)
            {
                if (Random.Range(0, 2) == 0)
                {
                    minLife = currentTowersLife[i];
                    minIndex = i;
                }
            }
        }

        return minIndex;
    }

    private void AdjustWeightLowLifeTower(bool isAi)
    {
        int towerIndex = GetLowLifeTowerIndex(isAi);

        float addValue = isAi ? aIProfileData.aIWallLifeModifier : aIProfileData.playerWallLifeModifier;

        if (towerIndex < 0)
        {
            Debug.LogWarning("Impossible de trouver une tour avec le moins de PV pour l'IA");
            return;
        }

        AddColumnsWeightValue(addValue, towerIndex);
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

    private void AdjustWeightEnemyInColumn()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            if (ColumnIsRevealed(i))
            {
                return;
            }

            bool containsEnemies = gridManager.UnitsInCol(SwitchColumn(i)) > 0;

            if (!containsEnemies)
            {
                return;
            }

            AddColumnsWeightValue(aIProfileData.enemyInColumnModifier, i);
        }
    }

    private void AdjustWeightConditionalEffectComplete()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            switch (lines[i].IsPlayerPossession())
            {
                case true:
                    AddColumnsWeightValue(aIProfileData.playerConditionalEffectCompleteModifier, i);
                    break;
                case false:
                    AddColumnsWeightValue(aIProfileData.aIConditionalEffectCompleteModifier, i);
                    break;
                case null:
                    AddColumnsWeightValue(aIProfileData.conditionalEffectUncompleteModifier, i);
                    break;
            }
        }
    }

    private void AdjustWeightProximityThreatPlayer()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            proximityThreatPlayer = Mathf.Clamp(gridManager.DistancePlayerSquad(SwitchColumn(i)),
                aIProfileData.minProximityThreatModifier, aIProfileData.maxProximityThreatModifier);
            AddColumnsWeightValue(proximityThreatPlayer, i);
        }
    }

    private void AdjustWeightProximityThreatAI()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            proximityThreatAI = Mathf.Clamp(gridManager.DistanceAISquad(SwitchColumn(i)),
                aIProfileData.minProximityThreatModifier, aIProfileData.maxProximityThreatModifier);
            AddColumnsWeightValue(proximityThreatAI, i);
        }
    }

    private void AdjustWeightEnemyNumberInColumn()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            var enemyMenace = gridManager.UnitsInCol(SwitchColumn(i)) * playerUnitMultiplicatorValue;

            var activeResponse = gridManager.UnitsInCol(SwitchColumn(i), true) * aiUnitMultiplicatorValue;

            var result = enemyMenace - activeResponse;

            AddColumnsWeightValue(result, i);
        }
    }

    private void AdjustWeightAllyNumberInColumn()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            var enemyMenace = gridManager.UnitsInCol(SwitchColumn(i)) * aiUnitMultiplicatorValue;

            var activeResponse = gridManager.UnitsInCol(SwitchColumn(i), true) * aiUnitMultiplicatorValue;

            var result = enemyMenace - activeResponse;

            AddColumnsWeightValue(result, i);
        }
    }

    private int ChooseColumn()
    {
        int index = -1;
        float biggestWeight = float.MinValue;

        for (int i = 0; i < totalColumns; i++)
        {
            if (gridManager.UnitsInCol(SwitchColumn(i), true) >= maxNumberOfUnits)
            {
                columnsWeight[i] = 0;
            }

            if (columnsWeight[i] > biggestWeight)
            {
                biggestWeight = columnsWeight[i];
                choosenWeight = columnsWeight[i];
                index = i;
            }
        }

        return index;
    }

    private DeckPattern ChoosePattern(DeckData deckData, float weight)
    {
        if (deckData.patterns == null || deckData.patterns.Count == 0)
        {
            Debug.LogError("Il n'y a pas de pattern dans le deck. Vérifiez le ScriptableObject.");
            return null;
        }

        List<DeckPattern> patterns = deckData.patterns;
        Dictionary<DeckPattern, float> patternWeights = new Dictionary<DeckPattern, float>();

        foreach (DeckPattern pattern in patterns)
        {
            float mainRangeChance = 60f;
            float neighborRangeChance = 10f;
            float otherRangeChance = 5f;

            if (weight >= pattern.weightRange.x && weight <= pattern.weightRange.y)
            {
                patternWeights[pattern] = mainRangeChance;
            }
            else if (Math.Abs(weight - pattern.weightRange.x) <= 10 || Math.Abs(weight - pattern.weightRange.y) <= 10)
            {
                patternWeights[pattern] = neighborRangeChance;
            }
            else
            {
                patternWeights[pattern] = otherRangeChance;
            }
        }

        float totalWeight = 0;
        foreach (var weightValue in patternWeights.Values)
        {
            totalWeight += weightValue;
        }

        float randomValue = Random.Range(0, totalWeight);

        float cumulativeWeight = 0;

        foreach (var entry in patternWeights)
        {
            cumulativeWeight += entry.Value;

            if (randomValue <= cumulativeWeight)
            {
                return entry.Key;
            }
        }

        return null;
    }


    private PatternUnit ChooseRandomUnitFromTemporaryList(List<PatternUnit> temporaryUnits)
    {
        if (temporaryUnits == null || temporaryUnits.Count == 0)
        {
            Debug.LogWarning("La liste des unités est vide ou nulle.");
            return null;
        }

        int randomIndex = Random.Range(0, temporaryUnits.Count);
        return temporaryUnits[randomIndex];
    }

    private void ExecuteDeploymentPhase()
    {
        DeckPattern selectedPattern = ChoosePattern(deckData, choosenWeight);

        if (selectedPattern == null)
        {
            Debug.LogError("Aucun pattern valide trouvé.");
            return;
        }

        StartCoroutine(DeployRandomUnitsFromPattern(selectedPattern));
    }

    private IEnumerator DeployRandomUnitsFromPattern(DeckPattern pattern)
    {
        List<PatternUnit> temporaryUnits = new List<PatternUnit>(pattern.unitsInPattern);
        while (temporaryUnits.Count > 0)
        {
            PatternUnit randomUnit = ChooseRandomUnitFromTemporaryList(temporaryUnits);
            if (randomUnit != null)
            {
                yield return
                    new WaitUntil(() =>
                        randomUnit.unit.cost <= inkManager.enemyInk);
                DeployUnit(randomUnit.unit, randomUnit.position);
                Debug.Log(randomUnit.unit.name + " a été déployée.");
                temporaryUnits.Remove(randomUnit);
                yield return new WaitForSeconds(0.3f);
            }
            else
            {
                Debug.LogWarning("Aucune unité valide sélectionnée pour déploiement.");
                yield break;
            }
        }

        Debug.Log("Toutes les unités du pattern ont été déployées.");
        yield return new WaitForSeconds(decisionTimeToDeployment);
        SendSquadInColumn();
        yield return new WaitForSeconds(decisionTimeToChooseNewColumn);

        InitializeColumnsWeight();
        CalculPhase();
    }

    private void DeployUnit(UnitScriptable unit, Vector2 position)
    {
        gridManager.Spawning(unit, false, PlaceUnitInColumn(position));
    }

    private void SendSquadInColumn()
    {
        switch (choosenColumn)
        {
            case Column.left:
                gridManager.SendSquad(gridManager.IAleft);
                break;
            case Column.middle:
                gridManager.SendSquad(gridManager.IAmiddle);
                break;
            case Column.right:
                gridManager.SendSquad(gridManager.IAright);
                break;
        }
    }

    private Vector2 PlaceUnitInColumn(Vector2 unitPosition)
    {
        Vector2 position = Vector2.zero;

        switch (choosenColumn)
        {
            case Column.left:
                position = new Vector2(-1 + unitPosition.x, 6 + unitPosition.y + 1); //changer la valeur en testant
                break;
            case Column.middle:
                position = new Vector2(1 + unitPosition.x, 6 + unitPosition.y + 1);
                break;
            case Column.right:
                position = new Vector2(3 + unitPosition.x, 6 + unitPosition.y + 1);
                break;
        }

        return position;
    }

    private void AddColumnsWeightValue(float value, int index)
    {
        columnsWeight[index] += value;
    }

    private IEnumerator StartPhases()
    {
        yield return new WaitForSeconds(0.5f);
        Initialize();
    }
}