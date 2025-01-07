using UnityEngine;

[CreateAssetMenu(fileName = "UnitSpeedBoostEffect", menuName = "ScriptableObjects/IEffect/UnitSpeedBoostEffect")]
public class UnitSpeedBoostEffect : ScriptableObject, IEffect
{
    [SerializeField] private float boostValue;

    public void ApplyEffect(Unit unit, bool isPlayer)
    {
        unit.data.moveSpeed += boostValue;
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