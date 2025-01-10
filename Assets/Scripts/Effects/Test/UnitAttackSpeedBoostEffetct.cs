using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackSpeedBoostEffect",
    menuName = "ScriptableObjects/IEffect/UnitAttackSpeedBoostEffect")]
public class UnitAttackSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("C'est un pourcentage")]
    private float boostValue = 0.5f;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            unit.bonusAttackSpeed = boostValue;
            Debug.Log(unit.bonusAttackSpeed);

            return;
        }

        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusAttackSpeed = boostValue;
                Debug.Log(units[i].bonusAttackSpeed);
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusAttackSpeed = 0;
                Debug.Log(units[i].bonusAttackSpeed);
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