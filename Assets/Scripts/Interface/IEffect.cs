using System.Collections.Generic;

public interface IEffect
{
    public void ApplyEffect(Unit unit, bool isPlayer);
    public bool IsConditional(); //celui là sera utile plus tard pour les effets qui demandent des conditions

    public bool UnlockedForPlayer(bool isPlayer = true);

    public bool IsUnlocked();
}   
