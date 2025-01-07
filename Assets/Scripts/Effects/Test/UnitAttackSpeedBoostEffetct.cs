using UnityEngine;

[CreateAssetMenu(fileName = "UnitAttackSpeedBoostEffect", menuName = "ScriptableObjects/IEffect/UnitAttackSpeedBoostEffect")]
public class UnitAttackSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(Unit unit, bool isPlayer)
    {
        unit.data.attackSpeed += boostValue;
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