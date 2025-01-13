using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitSpeedBoostEffect", menuName = "ScriptableObjects/IEffect/UnitSpeedBoostEffect")]
public class UnitSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("C'est un pourcentage")]
    private float boostValue = 0.5f;
    
    public Sprite effectIcon;
    private IEffect effectImplementation;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            unit.bonusSpeed = boostValue;
            return;
        }

        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].bonusSpeed = boostValue;
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].bonusSpeed = 0;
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

    public Sprite GetEffectIcon()
    {
        return effectIcon;
    }
}