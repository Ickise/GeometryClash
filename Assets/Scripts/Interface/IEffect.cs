public interface IEffect
{
    public void ApplyEffect(Character player, AI ai);
    public bool CanActivate(Character player, AI ai); //celui là sera utile plus tard pour les effets qui demandent des conditions
}   
