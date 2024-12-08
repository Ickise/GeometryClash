public abstract class BaseState
{
    public abstract void Entry(AI ai);
    public abstract void Update(AI ai);
    public abstract void Exit(AI ai);
}