using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SecondTestEffect", menuName = "ScriptableObject/IEffect/SecondTest")]
public class SecondTestEffect : ScriptableObject, IEffect
{

    public void ApplyEffect(List<Unit> units)
    {
        throw new System.NotImplementedException();
    }

    public bool IsConditional()
    {
        return false;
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