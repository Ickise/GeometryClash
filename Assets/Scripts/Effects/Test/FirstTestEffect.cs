using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstTestEffect", menuName = "ScriptableObject/IEffect/FirstTest")]
public class FirstTestEffect : ScriptableObject, IEffect
{
    [SerializeField] private bool isConditional; 
    public void ApplyEffect(List<Unit> units)
    {
        throw new System.NotImplementedException();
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