using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AI : Character
{
    [SerializeField] private List<AIProfileData> aiProfiles;

    private List<int> columnWeight;
    private int totalWeight;
    
    protected override void Initialize()
    {
        AIProfileData aiProfile = RandomProfile();

        SetName(aiProfile.aiNameProfile);
        SetLeaguePoints(aiProfile.aiLeaguePointProfile);
    }
    
    private AIProfileData RandomProfile()
    {
        int randomNumber = Random.Range(0, aiProfiles.Count);

        return aiProfiles[randomNumber];
    }

    protected override void PlaceUnit(Unit unit, Vector2Int position)
    {
    }
}