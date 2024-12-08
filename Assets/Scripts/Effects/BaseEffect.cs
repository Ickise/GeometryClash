public abstract class BaseEffect : IEffect
{
    protected float activationTime; 
    protected bool isActive; 
    
    public BaseEffect(float activationTime)
    {
        this.activationTime = activationTime;
        this.isActive = false;
    }

    public abstract void ApplyEffect(Character player, AI ai);

    public abstract bool CanActivate(Character player, AI ai);
}