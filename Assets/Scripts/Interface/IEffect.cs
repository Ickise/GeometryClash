using System.Collections.Generic;

public interface IEffect
{
    public void ApplyEffect(List<Unit> units);
    public bool IsConditional(); //celui là sera utile plus tard pour les effets qui demandent des conditions

    public bool IsComplete(Character player, AI ai);

    public bool UnlockedForPlayer(bool isPlayer = true);

    public bool IsUnlocked();
    
    
}   
