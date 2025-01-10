using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BoostInkProductionEffect",
    menuName = "ScriptableObjects/IEffect/BoostInkProductionEffect")]
public class BoostInkProductionEffect : ScriptableObject, IEffect
{
    [SerializeField] private int boostValue = 1;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        Debug.Log("hey");
        if (isPlayer)
        {
            InkManager.instance.IncreaseInkProduction(boostValue, true);
        }
        else
        {
            InkManager.instance.IncreaseInkProduction(boostValue, false);
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        Debug.Log("hey");

        if (isPlayer)
        {
            InkManager.instance.DecreaseInkProduction(boostValue, true);
        }
        else
        {
            InkManager.instance.DecreaseInkProduction(boostValue, false);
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