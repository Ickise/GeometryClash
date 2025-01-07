using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitCostReductionEffect", menuName = "ScriptableObjects/IEffect/UnitCostReductionEffect")]
public class UnitCostReductionEffect : ScriptableObject, IEffect
{
    [SerializeField] private float discount;

    public void ApplyEffect(Unit unit, bool isPlayer)
    {
        if (unit.data.type == ChooseRandomType())
        {
            float discountAmount = unit.data.cost * (discount / 100);

            int discountPrice = (int)(unit.data.cost - discountAmount);
            InkManager.instance.IncreaseInk(discountPrice, isPlayer);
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
}