using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackBoostEffect", menuName = "ScriptableObjects/IEffect/UnitAttackBoostEffect")]
public class UnitAttackBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(Unit unit, bool isPlayer)
    {
        unit.data.attack += boostValue;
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