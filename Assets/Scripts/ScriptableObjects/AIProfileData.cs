using UnityEngine;

[CreateAssetMenu(fileName = "NewAIProfileData", menuName = "ScriptableObjects/AI/AI Profile Data")]
public class AIProfileData : ScriptableObject
{
    public Deck aiDeckProfile;

    public int aiLeaguePointProfile;
    public int aiHealthProfile;

    public string aiNameProfile;
    
    public AIBehavior aiBehaviorProfile;
}