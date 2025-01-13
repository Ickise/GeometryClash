using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewAIProfileData", menuName = "ScriptableObjects/AI/AI Profile Data")]
public class AIProfileData : ScriptableObject
{
    [Header("Settings"), Tooltip("Deck de l'IA")]
    public DeckData aiDeckProfile;

    [Tooltip("Les points de ligue de l'IA pour du réalisme")]
    public int aiLeaguePointProfile;

    [Tooltip("Nom de l'IA")] public string aiNameProfile;
    [Tooltip("Nom de l'IA")] public string possibleNames;
    [Tooltip("Nom de l'IA")] public string currentName;
    [Tooltip("Nom de l'IA")] public List<Sprite> possiblesLogo;
    [Tooltip("Nom de l'IA")] public Sprite currentLogo;
    public int level = 2;
    public int rank = 2;

    [Tooltip("Profil de l'IA si elle est offensive, défensive ou bien équilibrée")]
    public AIBehavior aiBehaviorProfile;

    [Header("Added values to ImportanceVoie"),
     Tooltip("Cette valeur correspond à La muraille de l’IA sur la voie a-t-elle le moins de vie des 3 ?")]
    public float aIWallLifeModifier;

    [Tooltip("Cette valeur correspond à La muraille ennemie de la voie a-t-elle le moins de vie des 3 ?")]
    public float playerWallLifeModifier;

    [Tooltip("Cette valeur correspond à La voie est-elle révélée ? -> Y’a-t-il des unités ennemies sur la voie ?")]
    public float enemyInColumnModifier;

    [Tooltip("Cette valeur correspond à La voie a-t-elle un effet conditionnel pas encore rempli ?")]
    public float conditionalEffectUncompleteModifier;

    [Tooltip("Cette valeur correspond à L’effet conditionnel a-t-il été remporté par l’IA ?")]
    public float aIConditionalEffectCompleteModifier;

    [Tooltip("Cette valeur correspond à L’effet conditionnel a-t-il été remporté par le joueur ?")]
    public float playerConditionalEffectCompleteModifier;

    [Tooltip("Cette valeur correspond à Minimum ProximitéMenace")]
    public float minProximityThreatModifier;

    [Tooltip("Cette valeur correspond à Maximum ProximitéMenace")]
    public float maxProximityThreatModifier;

    [Tooltip("Cette valeur correspond au multiplicateur appliqué au nombre d'unité du joueur présente dans la voie")]
    public float playerUnitMultiplicatorModifier;

    [Tooltip("Cette valeur correspond au multiplicateur appliqué au nombre d'unité de l'IA présente dans la voie")]
    public float aiUnitMultiplicatorModifier;
}