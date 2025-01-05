using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeckData", menuName = "ScriptableObjects/Deck/DeckData")]
public class DeckData : ScriptableObject
{
    [Serializable]
    public class DeckPattern
    {
        public string patternName;
        public List<PatternUnit> unitsInPattern;
    }
//peut être ajouté quelque part ici le fait que tel pattern est choisi pour telle valeur
    [Serializable]
    public class PatternUnit
    {
        public UnitScriptable unit;
        public Vector2Int position;
    }
    
    public List<UnitScriptable> units;

    public int level;

    public List<DeckPattern> patterns;
}