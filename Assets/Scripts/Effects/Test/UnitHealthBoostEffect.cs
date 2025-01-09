using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitHealthBoostEffect", menuName = "ScriptableObjects/IEffect/UnitHealthBoostEffect")]
public class UnitHealthBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private int boostValue;

    public void ApplyEffect(List<Unit> units, bool isPlayer)
    {
       // unit.life += boostValue; mettre en public
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
       // unit.life += boostValue;
    }

    public bool UnlockedForPlayer(bool isPlayer = true)
    {
        throw new System.NotImplementedException();
    }

    public bool IsUnlocked()
    {
        throw new System.NotImplementedException();
    }

    public bool AffectEnemy()
    {
        return false;
    }
}