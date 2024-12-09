using UnityEngine;

[CreateAssetMenu(fileName = "FirstTestEffect", menuName = "ScriptableObject/IEffect/FirstTest")]
public class FirstTestEffect : ScriptableObject, IEffect
{
    public void ApplyEffect(Character player, AI ai)
    {
        Debug.Log("FirstTestEffect");
    }

    public bool CanActivate(Character player, AI ai)
    {
        return true;
    }
}