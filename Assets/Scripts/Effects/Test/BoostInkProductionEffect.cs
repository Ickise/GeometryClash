using UnityEngine;

[CreateAssetMenu(fileName = "SecondTestEffect", menuName = "ScriptableObject/IEffect/SecondTest")]
public class BoostInkProductionEffect : ScriptableObject, IEffect
{
    [SerializeField] private bool isConditional;

    [SerializeField] private int boostValue;
    
    public void ApplyEffect(Unit unit, bool isPlayer)
    {
       InkManager.instance.IncreaseInk(boostValue, isPlayer);
       InkManager.instance.IncreaseInk(boostValue, !isPlayer);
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