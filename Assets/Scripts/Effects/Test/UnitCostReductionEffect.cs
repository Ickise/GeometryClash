using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstTestEffect", menuName = "ScriptableObject/IEffect/FirstTest")]
public class UnitCostReductionEffect : ScriptableObject, IEffect
{
    [SerializeField] private bool isConditional;

    [SerializeField] private float discount;

    public void ApplyEffect(Unit unit, bool isPlayer)
    {
        if (unit.data.type == ChooseRandomType())
        {
            float discountAmount = unit.data.cost * (discount / 100);

            int discountPrice = (int)(unit.data.cost - discountAmount);
            //  Debug.Log($"ink avant: {InkManager.instance.enemyInk}");
            //  Debug.Log($"original price : {unit.data.cost} and discount price with 10 reduction : {discountPrice} ink après: {InkManager.instance.enemyInk}");
            InkManager.instance.IncreaseInk(discountPrice, isPlayer);
            // Debug.Log($"ink après : {InkManager.instance.enemyInk}");
        }
    }

    private Type ChooseRandomType()
    {
        List<Type> enumList = new List<Type>((Type[])Enum.GetValues(typeof(Type)));
        int randomIndex = UnityEngine.Random.Range(0, enumList.Count);

        return enumList[randomIndex];
    }

    public bool IsConditional()
    {
        return isConditional;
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