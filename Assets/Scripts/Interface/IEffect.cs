using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public interface IEffect
{
    public void ApplyEffect([CanBeNull] List<Unit> units, bool isPlayer, [CanBeNull] Unit unit); //voir pour trouver une condition qui empêche l'update en permanence de donner les bonus

    public void RemoveEffect(List<Unit> units, bool isPlayer);
    
    public bool UnlockedForPlayer(bool isPlayer = true);

    public bool IsUnlocked();

    public bool AffectEnemy();
    
    public Sprite GetEffectIcon();
}   
