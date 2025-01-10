using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackBoostEffect", menuName = "ScriptableObjects/IEffect/UnitAttackBoostEffect")]
public class UnitAttackBoostEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("C'est un pourcentage")] private float boostValue = 0.5f;
    
    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            unit.bonusDamage = boostValue;
            Debug.Log(unit.bonusDamage);
            return;
        }

        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusDamage = boostValue;
                Debug.Log(units[i].bonusDamage);
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusDamage = 0;
                Debug.Log(units[i].bonusDamage);
            }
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