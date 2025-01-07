public interface IEffect
{
    public void ApplyEffect(Unit unit, bool isPlayer);

    public bool UnlockedForPlayer(bool isPlayer = true);

    public bool IsUnlocked();
}   
