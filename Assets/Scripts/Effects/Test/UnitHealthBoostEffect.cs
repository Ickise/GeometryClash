using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitHealthBoostEffect", menuName = "ScriptableObjects/IEffect/UnitHealthBoostEffect")]
public class UnitHealthBoostEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("C'est un int donc il faut mettre le nombre exact de PV que cela va ajouter en bonus à l'unité")]
    private int boostValue = 50;
    
    public Sprite effectIcon;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            unit.Regenarate(boostValue);
            return;
        }

        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].Regenarate(boostValue);
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        if (units.Count > 0)
        {
            for (int i = 0; i < units.Count; i++)
            {
                units[i].Regenarate(-boostValue);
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

    public Sprite GetEffectIcon()
    {
        return effectIcon;
    }
}