using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackBoostEffect", menuName = "ScriptableObjects/IEffect/UnitAttackBoostEffect")]
public class UnitAttackBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.attack += boostValue;
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.attack -= boostValue;
        }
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