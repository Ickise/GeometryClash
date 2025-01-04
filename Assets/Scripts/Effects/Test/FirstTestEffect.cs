using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstTestEffect", menuName = "ScriptableObject/IEffect/FirstTest")]
public class FirstTestEffect : ScriptableObject, IEffect
{
    
    public void ApplyEffect(List<Unit> units)
    {
        throw new System.NotImplementedException();
    }

    public bool IsConditional()
    {
        return true;
    }

    public bool IsComplete(Character player, AI ai)
    {
        if (!IsConditional())
        {
            return false;
        }

        return true;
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