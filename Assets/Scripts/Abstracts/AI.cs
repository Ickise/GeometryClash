using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AI : Character
{
    [SerializeField] private List<AIProfileData> aiProfiles;

    private AIBehavior aiBehavior;
    private void Start()
    {
        Initialize();
    }

    protected override void Initialize()
    {
        AIProfileData aiProfile = RandomProfile();

        StartingDeck(aiProfile.aiDeckProfile);
        SetName(aiProfile.aiNameProfile);
        SetLeaguePoints(aiProfile.aiLeaguePointProfile);
        SetMaxHealth(aiProfile.aiHealthProfile);
        SetAIBehavior(aiProfile.aiBehaviorProfile);
    }

    protected override void PlaceUnit(Unit unit, Vector2Int position)
    {
    }

    private AIProfileData RandomProfile()
    {
        int randomNumber = Random.Range(0, aiProfiles.Count);

        return aiProfiles[randomNumber];
    }

    private void SetAIBehavior(AIBehavior newAIBehavior)
    {
        aiBehavior = newAIBehavior;
    }

    private void ExecuteActions()
    {
        
    }
}