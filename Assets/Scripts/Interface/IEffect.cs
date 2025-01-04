public interface IEffect
{
    public void ApplyEffect(Character player, AI ai);
    public bool IsConditional(); //celui là sera utile plus tard pour les effets qui demandent des conditions

    public bool IsComplete(Character player, AI ai);
}   
