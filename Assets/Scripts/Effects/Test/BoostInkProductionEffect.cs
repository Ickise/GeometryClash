using UnityEngine;

[CreateAssetMenu(fileName = "BoostInkProductionEffect", menuName = "ScriptableObjects/IEffect/BoostInkProductionEffect")]
public class BoostInkProductionEffect : ScriptableObject, IEffect
{
    [SerializeField] private int boostValue;
    
    public void ApplyEffect(Unit unit, bool isPlayer)
    {
       InkManager.instance.IncreaseInk(boostValue, isPlayer);
       InkManager.instance.IncreaseInk(boostValue, !isPlayer);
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