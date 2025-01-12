using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitCostReductionEffect", menuName = "ScriptableObjects/IEffect/UnitCostReductionEffect")]
public class UnitCostReductionEffect : ScriptableObject, IEffect
{
    [SerializeField, Tooltip("Considérez que c'est un pourcentage donc une valeur entre 0 et 1"), Range(0f, 1f)]
    private float discount;
    
    public Sprite effectIcon;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        if (unit != null)
        {
            if (unit.data.type == ChooseRandomType())
            {
                unit.costReduction = unit.data.cost * discount;

                InkManager.instance.IncreaseInk((int)(unit.data.cost - unit.costReduction), isPlayer);
            }

            return;
        }

        if (units.Count == 0) return;

        for (int i = 0; i < units.Count; i++)
        {
            if (units[i].data.type == ChooseRandomType())
            {
                units[i].costReduction = units[i].data.cost * discount;

                InkManager.instance.IncreaseInk((int)(units[i].data.cost - units[i].costReduction), isPlayer);
            }
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        if (units.Count == 0) return;

        for (int i = 0; i < units.Count; i++)
        {
            if (units[i].data.type == ChooseRandomType())
            {
                units[i].costReduction = 0;
            }
        }
    }

    private Type ChooseRandomType()
    {
        List<Type> enumList = new List<Type>((Type[])Enum.GetValues(typeof(Type)));
        int randomIndex = UnityEngine.Random.Range(0, enumList.Count);

        return enumList[randomIndex];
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