using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WallLostHpEffect", menuName = "ScriptableObjects/IEffect/WallLostHpEffect")]
public class WallLostHpEffect : ScriptableObject, IEffect
{
    [SerializeField] private int hpToLoose;
    public Sprite effectIcon;

    public void ApplyEffect(List<Unit> units, bool isPlayer, Unit unit)
    {
        //à faire avec unit
        bool playerTurretCantTakeAnymore = false;
        bool aITurretCantTakeAnymore = false;
        
        if (isPlayer && !playerTurretCantTakeAnymore)
        {
            GridManager.gridManager.enemyTower[GetActiveColumn()].TakeDamage(hpToLoose);
            playerTurretCantTakeAnymore = true;
        }
        else if (!isPlayer && !aITurretCantTakeAnymore)
        {
            GridManager.gridManager.playerTower[GetActiveColumn()].TakeDamage(hpToLoose);
            aITurretCantTakeAnymore = true;
        }
    }

    public void RemoveEffect(List<Unit> units, bool isPlayer)
    {
        
    }

    private int GetActiveColumn()
    {
        for (int i = 0; i < EffectManager.instance.columnEffects.Count; i++)
        {
            if (EffectManager.instance.columnEffects[i] == this)
            {
                return i;
            }
        }

        return -1;
    }

    public bool UnlockedForPlayer(bool isPlayer = true)
    {
        throw new System.NotImplementedException();
    }

    public bool IsUnlocked()
    {
        throw new System.NotImplementedException();
    }

    public bool AffectEnemy()
    {
        return true;
    }

    public Sprite GetEffectIcon()
    {
        return effectIcon;
    }
}