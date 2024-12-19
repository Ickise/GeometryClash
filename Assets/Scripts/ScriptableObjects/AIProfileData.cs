using UnityEngine;

[CreateAssetMenu(fileName = "NewAIProfileData", menuName = "ScriptableObjects/AI/AI Profile Data")]
public class AIProfileData : ScriptableObject
{
    public Deck aiDeckProfile;

    public int aiLeaguePointProfile;
    public int aiHealthProfile;
    public int leastAiWallHealthValue;
    public int leastPlayerWallHealthValue;
    public int columnWithUnitsValue;
    public int effectConditionalNoGetValue;
    public int effectConditionalGetByEnemyValue;
    public int effectConditionalGetByAiValue;
    public int minPromityMenace;
    public int maxPromityMenace;

    public string aiNameProfile;
    
    public AIBehavior aiBehaviorProfile;
}