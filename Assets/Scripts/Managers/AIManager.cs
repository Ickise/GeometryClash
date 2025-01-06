using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AiManagerV2 : MonoBehaviour
{
    [SerializeField, Header("Settings")] private int maxY = 6;
    [SerializeField] private int totalColumns = 3;

    [SerializeField, Tooltip("Temps de décision pour choisir une autre unité lorsque l'IA n'a pas assez d'encre")]
    private float decisionTimeToChangeUnit = 3f;

    [SerializeField, Tooltip("Temps de décision pour envoyer l'escouade")]
    private float decisionTimeToDeployment = 3f;

    [SerializeField, Tooltip("Temps de décision pour relancer le phase de choix de la colonne")]
    private float decisionTimeToChooseNewColumn = 3f;

    [SerializeField, Tooltip("Temps de décision entre chaque placement d'unité")]
    private float decisionTimeToPlaceUnit = 3f;

    [SerializeField, Header("References")] private List<Tower> currentAiTowers;
    [SerializeField] private List<Tower> currentPlayerTowers;

    [SerializeField] private ChooseAiProfile chooseAiProfile;

    [SerializeField, Header("Debug")] private List<float> columnsWeight;

    private List<float> currentAiTowersLife;
    private List<float> currentPlayerTowersLife;

    private List<Transform> currentAiTowersTransforms;

    private List<IEffect> columnEffects;

    private EffectManager effectManager;
    private GridManager gridManager;

    private float proximityThreat = 0f;

    private int menace;
    private int activeResponse;

    private Column choosenColumn;

    private AIProfileData aIProfileData;

    private DeckData deckData;

    private void Start()
    {
        StartCoroutine(TestCoroutine());
    }

    private void Initialize()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManager.gridManager;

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
        ExecuteDeploymentPhase(columnsWeight[ChooseColumn()]);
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
        }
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

    private void AdjustWeightConditionalEffectComplete()
    {
        for (int i = 0; i < totalColumns; i++)
        {
            if (!IsConditionalEffect(i))
            {
                //  Debug.Log($"La colonne {columnEffects[i]} n'a pas un effet conditionnel");
                return;
            }

            if (!gridManager.EffectInCol(SwitchColumn(i), true) && !gridManager.EffectInCol(SwitchColumn(i)))
            {
                // Debug.Log(
                //       $"La colonne {columnEffects[i]} a gagné des points puisque son effet est conditionnel mais pas débloqué par joueur et IA");
                AddColumnsWeightValue(aIProfileData.conditionalEffectUncompleteModifier, i);
            }
            else if (gridManager.EffectInCol(SwitchColumn(i), true))
            {
                //   Debug.Log(
                //       $"La colonne {columnEffects[i]} a gagné des points puisque son effet est condtionnel et complété par l'IA");
                AddColumnsWeightValue(aIProfileData.aIConditionalEffectCompleteModifier, i);
            }
            else if (gridManager.EffectInCol(SwitchColumn(i)))
            {
                //   Debug.Log(
                //       $"La colonne {columnEffects[i]} a perdu des points puisque son effet est condtionnel mais complété par le joueur");
                RemoveColumnsWeightValue(aIProfileData.playerConditionalEffectCompleteModifier, i);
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

    private DeckPattern ChoosePattern(float value, DeckData deckData)
    {
        if (deckData.patterns == null || deckData.patterns.Count == 0)
        {
            Debug.LogError("Il n'y a pas de pattern dans le deck vérifier le Scriptable Object");
            return null;
        }

        int index = Mathf.Clamp(Mathf.FloorToInt(value / 10f), 0, deckData.patterns.Count - 1);
        return deckData.patterns[index];
    }

    private PatternUnit ChooseRandomUnitFromTemporaryList(List<PatternUnit> temporaryUnits)
    {
        if (temporaryUnits == null || temporaryUnits.Count == 0)
        {
            Debug.LogError("Liste temporaire vide ou non valide");
            return null;
        }

        int randomIndex = Random.Range(0, temporaryUnits.Count);
        return temporaryUnits[randomIndex];
    }

    private void ExecuteDeploymentPhase(float calculatedValue)
    {
        DeckPattern selectedPattern = ChoosePattern(calculatedValue, deckData);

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

        if (temporaryUnits == null || temporaryUnits.Count == 0)
        {
            Debug.LogError("Pattern non valide ou vide");
            yield break;
        }

        while (temporaryUnits.Count > 0)
        {
            List<PatternUnit> deployableUnits = temporaryUnits
                .FindAll(unit => unit.unit.cost <= InkManager.instance.enemyInk);

            if (deployableUnits.Count == 0)
            {
                Debug.LogWarning("Aucune unité déployable avec l'encre disponible.");
                yield return new WaitForSeconds(decisionTimeToChangeUnit);
            }

            PatternUnit randomUnit = ChooseRandomUnitFromTemporaryList(temporaryUnits);

            if (randomUnit != null)
            {
                if (randomUnit.unit.cost <= InkManager.instance.enemyInk)
                {
                    DeployUnit(randomUnit.unit, randomUnit.position);

                    temporaryUnits.Remove(randomUnit);
                    yield return new WaitForSeconds(decisionTimeToPlaceUnit);
                }
            }
            else
            {
                Debug.LogWarning("Aucune unité à déployer.");
                yield break;
            }
        }

        Debug.Log("Toutes les unités du pattern ont été déployées.");

        yield return new WaitForSeconds(decisionTimeToDeployment);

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

        yield return new WaitForSeconds(decisionTimeToChooseNewColumn);

        InitializeColumnsWeight();
        CalculPhase();
    }

    private void DeployUnit(UnitScriptable unit, Vector2 position)
    {
        gridManager.Spawning(unit, false, PlaceUnitInColumn(position));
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

    private IEnumerator TestCoroutine()
    {
        yield return new WaitForSeconds(5f);
        Initialize();
    }
}