using UnityEngine;

public class SecondState : BaseState
{
    public override void Entry(AI ai)
    {
        Debug.Log("Start first state");
    }

    public override void Update(AI ai)
    {
        Debug.Log("First state Update");

        //   ai.SwitchState(ai.STATE);
    }

    public override void Exit(AI ai)
    {
        Debug.Log("Quit first state");
    }
}