using UnityEngine;

[CreateAssetMenu(fileName = "FirstTestEffect", menuName = "ScriptableObject/IEffect/FirstTest")]
public class FirstTestEffect : ScriptableObject, IEffect
{
    public void ApplyEffect(Character player, AI ai)
    {
        Debug.Log("FirstTestEffect");
    }

    public bool IsConditional()
    {
        return true;
    }

    public bool IsComplete(Character player, AI ai)
    {
        if (!IsConditional())
        {
            return false;
        }

        return true;
    }
}