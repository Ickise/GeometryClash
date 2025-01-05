using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeckData", menuName = "ScriptableObjects/Deck/DeckData")]
public class DeckData : ScriptableObject
{
    public List<UnitScriptable> units;

    public int level;
}
