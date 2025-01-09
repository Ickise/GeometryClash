using System.Collections.Generic;

public interface IEffect
{
    public void ApplyEffect(List<Unit> units, bool isPlayer); //voir pour trouver une condition qui empêche l'update en permanence de donner les bonus

    public void RemoveEffect(List<Unit> units, bool isPlayer);
    
    public bool UnlockedForPlayer(bool isPlayer = true);

    public bool IsUnlocked();

    public bool AffectEnemy();
}   
