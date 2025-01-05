using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(menuName = "LootTableData")]
public class ChooseAiProfile : ScriptableObject
{
    [Serializable]
    public class AiProfileDrop
    {
        public AIProfileData aiProfileData;

        [Tooltip(
            "Plus le weight est grand, plus le profile a de chance d'être drop, le weight est un float tel que 500 / 1000 / 2,2345929 / etc...")]
        public float weight;
    }

    [SerializeField] private List<AiProfileDrop> aITable;

    [SerializeField] private float totalWeightAiTable;

    private float TotalWeightAiTable
    {
        get
        {
            CalculateTotalWeightAi();

            return totalWeightAiTable;
        }
    }

    private void CalculateTotalWeightAi()
    {
        totalWeightAiTable = 0f;
        foreach (var drop in aITable)
        {
            totalWeightAiTable += drop.weight;
        }
    }

    public AIProfileData GetDrop()
    {
        float randomNumber = Random.Range(0, TotalWeightAiTable);

        float currentProbability = 0;

        foreach (var drop in aITable)
        {
            currentProbability += drop.weight;

            if (currentProbability > randomNumber)
            {
                Debug.Log($"Le profile choisit pour cette partie est {drop.aiProfileData.aiNameProfile}");

                return drop.aiProfileData;
            }
        }

        return aITable[0].aiProfileData;
    }

    public DeckData GetDeck(AIProfileData selectedProfile)
    {
        if (selectedProfile == null)
        {
            Debug.LogError(
                "Le profil de l'IA n'a pas été initialisé, il faut faire InitializeAiProfile() avant GetDeck()");
            return null;
        }

        DeckData aiDecks = selectedProfile.aiDeckProfile;

        Debug.Log($"Le deck choisit pour cette partie est {aiDecks.name}");
        return aiDecks;
    }
}