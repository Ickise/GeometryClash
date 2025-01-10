using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitSpeedBoostEffect", menuName = "ScriptableObjects/IEffect/UnitSpeedBoostEffect")]
public class UnitSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("C'est un pourcentage")]
    private float boostValue = 0.5f;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            unit.bonusSpeed = boostValue;
            Debug.Log(unit.bonusSpeed);
            return;
        }

        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusSpeed = boostValue;
                Debug.Log(units[i].bonusSpeed);
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].bonusSpeed = 0;
            Debug.Log(units[i].bonusSpeed);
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