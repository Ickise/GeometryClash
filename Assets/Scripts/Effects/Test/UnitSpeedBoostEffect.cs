using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitSpeedBoostEffect", menuName = "ScriptableObjects/IEffect/UnitSpeedBoostEffect")]
public class UnitSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.moveSpeed += boostValue;
            Debug.Log(units[i].data.moveSpeed);
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        for (int i = 0; i < units.Count; i++)
        {
            units[i].data.moveSpeed -= boostValue;
            Debug.Log(units[i].data.moveSpeed);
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