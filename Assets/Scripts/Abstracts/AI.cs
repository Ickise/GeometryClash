using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AI : Character
{
    [SerializeField] private List<AIProfileData> aiProfiles;

    private AIBehavior aiBehavior;

    private List<int> columnWeight;
    private int totalWeight;
    
    private void Start()
    {
       // Initialize();
    }

    protected override void Initialize()
    {
        AIProfileData aiProfile = RandomProfile();

        SetAIBehavior(aiProfile.aiBehaviorProfile);
        StartingDeck(aiProfile.aiDeckProfile);
        SetName(aiProfile.aiNameProfile);
        SetLeaguePoints(aiProfile.aiLeaguePointProfile);
        SetMaxHealth(aiProfile.aiHealthProfile);
    }
    
    private void Update()
    {
        //currentState.Update(this);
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

    protected override void PlaceUnit(Unit unit, Vector2Int position)
    {
    }
}