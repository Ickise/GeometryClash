using UnityEngine;

[CreateAssetMenu(fileName = "LastTestEffect", menuName = "ScriptableObject/IEffect/LastTest")]
public class LastTestEffect : ScriptableObject, IEffect
{
    public void ApplyEffect(Character player, AI ai)
    {
        Debug.Log("LastTestEffect");
    }

    public bool CanActivate(Character player, AI ai)
    {
        return true;
    }
}