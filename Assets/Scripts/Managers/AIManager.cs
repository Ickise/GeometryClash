using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField, Header("Settings")] private int totalColumns = 3;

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

    [SerializeField] private ChooseAiProfile chooseAiProfile;

    [SerializeField, Header("Debug")] private List<float> columnsWeight;

    [SerializeField]  private List<float> currentAiTowersLife;
    [SerializeField]  private List<float> currentPlayerTowersLife;

    private List<Transform> currentAiTowersTransforms;

    private EffectManager effectManager;
    private GridManager gridManager;
    private InkManager inkManager;

    private float proximityThreat = 0f;
    private float decisionTimeToDeployment = 0f;
    private float decisionTimeToChooseNewColumn = 0f;

    private int menace;
    private int activeResponse;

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

        AdjustWeightProximityThreat();

        AdjustWeightEnemyNumberInColumn();

        choosenColumn = SwitchColumn(ChooseColumn());
        Debug.Log(choosenColumn);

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

        //  Debug.Log($"La tour avec le moins de PV est celle de la colonne numéro {minIndex}");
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
       // Debug.Log($"Add value aIWallLifeModifier ou playerWallLifeModifier {addValue} + {towerIndex}");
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
                //  Debug.Log($"La colonne {i} ne contient pas d'ennemis");
                return;
            }

            AddColumnsWeightValue(aIProfileData.enemyInColumnModifier, i);
           // Debug.Log($"Add value aIProfileData.enemyInColumnModifier {aIProfileData.enemyInColumnModifier} + {i}");
        }
    }

    private void AdjustWeightConditionalEffectComplete()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            if (!effectManager.columnEffects[i].IsConditional())
            {
                //  Debug.Log($"La colonne {columnEffects[i]} n'a pas un effet conditionnel");
                return;
            }

            if (!gridManager.EffectInCol(SwitchColumn(i), true) && !gridManager.EffectInCol(SwitchColumn(i)))
            {
                // Debug.Log(
                //       $"La colonne {columnEffects[i]} a gagné des points puisque son effet est conditionnel mais pas débloqué par joueur et IA");
                AddColumnsWeightValue(aIProfileData.conditionalEffectUncompleteModifier, i);
               // Debug.Log(
                  //  $"Add value aIProfileData.conditionalEffectUncompleteModifier {aIProfileData.conditionalEffectUncompleteModifier} + {i}");
            }
            else if (gridManager.EffectInCol(SwitchColumn(i), true))
            {
                //   Debug.Log(
                //       $"La colonne {columnEffects[i]} a gagné des points puisque son effet est condtionnel et complété par l'IA");
                AddColumnsWeightValue(aIProfileData.aIConditionalEffectCompleteModifier, i);
              //  Debug.Log(
                   // $"Add value aIProfileData.aIConditionalEffectCompleteModifier {aIProfileData.aIConditionalEffectCompleteModifier} + {i}");
            }
            else if (gridManager.EffectInCol(SwitchColumn(i)))
            {
                //   Debug.Log(
                //       $"La colonne {columnEffects[i]} a perdu des points puisque son effet est condtionnel mais complété par le joueur");
                RemoveColumnsWeightValue(aIProfileData.playerConditionalEffectCompleteModifier, i);
               // Debug.Log(
               //     $"Remove value aIProfileData.playerConditionalEffectCompleteModifier {aIProfileData.playerConditionalEffectCompleteModifier} + {i}");
            }
        }
    }

    private void AdjustWeightProximityThreat()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            proximityThreat = Mathf.Clamp(gridManager.DistanceSquad(SwitchColumn(i)),
                aIProfileData.minProximityThreatModifier, aIProfileData.maxProximityThreatModifier);
            AddColumnsWeightValue(proximityThreat, i);
            //Debug.Log($"Add value proximityThreat {proximityThreat} + {i}");
            //   Debug.Log($"Menace de proximité valant {proximityThreat} de la colonne {i}");
        }
    }

    private void AdjustWeightEnemyNumberInColumn()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            menace = gridManager.UnitsInCol(SwitchColumn(i));
            activeResponse = gridManager.UnitsInCol(SwitchColumn(i), true);

            int result = menace - activeResponse;

            //  Debug.Log(
            //     $"La colonne {i} a ajouté {result} à son poids puisqu'elle affronte {menace} unités ennemies et a {activeResponse} unités");
            AddColumnsWeightValue(result, i);
//            Debug.Log($"Add value menace - activeResponse {result} + {i}");
        }
    }

    private int ChooseColumn()
    {
        int index = 0;
        float biggestWeight = columnsWeight[0];

        for (int i = 1; i < totalColumns; i++)
        {
            if (columnsWeight[i] > biggestWeight)
            {
                biggestWeight = columnsWeight[i];
                index = i;
            }
        }

        //   Debug.Log($"La colonne choisit est la numéro {index} avec un poids de {biggestWeight}");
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
              //  Debug.Log(entry.Key.patternName);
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
        DeckPattern selectedPattern = ChoosePattern(deckData, columnsWeight[ChooseColumn()]);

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
                position = new Vector2(-1 + unitPosition.x, 6 + unitPosition.y);
                break;
            case Column.middle:
                position = new Vector2(1 + unitPosition.x, 6 + unitPosition.y);
                break;
            case Column.right:
                position = new Vector2(3 + unitPosition.x, 6 + unitPosition.y);
                break;
        }

        return position;
    }

    private void AddColumnsWeightValue(float value, int index)
    {
        columnsWeight[index] += value;
    }

    private void RemoveColumnsWeightValue(float value, int index)
    {
        columnsWeight[index] -= value;
    }

    private IEnumerator StartPhases()
    {
        yield return new WaitForSeconds(0.5f);
        Initialize();
    }
}