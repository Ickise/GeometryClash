using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LastTestEffect", menuName = "ScriptableObject/IEffect/LastTest")]
public class LastTestEffect : ScriptableObject, IEffect
{
    [SerializeField] private bool isConditional;


    public void ApplyEffect(Unit unit, bool isPlayer)
    {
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