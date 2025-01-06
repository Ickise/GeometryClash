using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeckData", menuName = "ScriptableObjects/Deck/DeckData")]
public class DeckData : ScriptableObject
{
    //peut être ajouté quelque part ici le fait que tel pattern est choisi pour telle valeur

    public List<UnitScriptable> units;

    public int level;

    public List<DeckPattern> patterns;
}

[Serializable]
public class DeckPattern
{
    public string patternName;
    public List<PatternUnit> unitsInPattern;
    
    public Vector2 weightRange;
}

[Serializable]
public class PatternUnit
{
    public UnitScriptable unit;

    [Tooltip(
        "Cette variable correspond à la valeur ajoutée à la position programmée pour l'unité, 0 en X ça n'ajoute rien donc l'unité sera posée sur les cases de gauche et 1 sur celle de droite. 0 en Y elle sera placée sur les cases du bas et 1 sur celle du haut.")]
    public Vector2 position;
}