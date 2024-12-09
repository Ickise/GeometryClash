using UnityEngine;

[CreateAssetMenu(fileName = "SecondTestEffect", menuName = "ScriptableObject/IEffect/SecondTest")]
public class SecondTestEffect : ScriptableObject, IEffect
{
    public void ApplyEffect(Character player, AI ai)
    {
        Debug.Log("SecondTestEffect");
    }

    public bool CanActivate(Character player, AI ai)
    {
        return true;
    }
}