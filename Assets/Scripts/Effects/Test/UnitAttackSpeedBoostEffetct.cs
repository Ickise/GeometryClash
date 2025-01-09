using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackSpeedBoostEffect",
    menuName = "ScriptableObjects/IEffect/UnitAttackSpeedBoostEffect")]
public class UnitAttackSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.attackSpeed += boostValue;
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.attackSpeed -= boostValue;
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