using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{
    [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
    [SerializeField] private SpriteRenderer logoSpriteRenderer;

    [SerializeField] private GameObject lockImage;

    [SerializeField] private GameObject line;

    [SerializeField] private Collider2D lineCollider2D;

    [SerializeField] private int index;

    private List<Unit> aIUnits = new List<Unit>();
    private List<Unit> playerUnits = new List<Unit>();

    private IEffect lineEffect;

    private EffectManager effectManager;

    private GridManager gridManager;

    public bool testingIsPlayer;
    private bool isPlayerControl;
    private bool lastControl;

    private void Start()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManager.gridManager;
        lastControl = IsPlayerPossession();
        lineEffect = effectManager.columnEffects[index];
    }
    
    
    private void Update()
    {
        UpdateLinePosition();

        bool currentControl = IsPlayerPossession();
        
        if (currentControl != lastControl)
        {
            UpdateEffectControl(currentControl);
            lastControl = currentControl;
        }
        
        UpdateVisuals(testingIsPlayer);
        UpdateVisuals(currentControl);
        UpdateInfo(effectManager.IsColumnRevealed(index));
    }

    private void UpdateVisuals(bool isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        backgroundSpriteRenderer.color = isPlayer ? Color.blue : Color.red;

        logoSpriteRenderer.color = isPlayer
            ? (lineEffect.AffectEnemy() ? Color.red : Color.blue)
            : (lineEffect.AffectEnemy() ? Color.blue : Color.red);
    }

    private void UpdateInfo(bool isRevealed)
    {
        if (isRevealed)
        {
            lockImage.SetActive(false);
        }
    }

    private void UpdateLinePosition()
    {
        line.transform.position = new Vector3(line.transform.position.x, Mathf.Clamp(line.transform.position.y, 1, 5));
    }

    private bool IsPlayerPossession()
    {
        return line.transform.position.x > 2.5f;
    }

    private void UpdateEffectControl(bool isPlayer)
    {
        if (isPlayer)
        {
            ApplyEffectToUnits(GetUnitInLine(isPlayer), true);
            RemoveEffectFromUnits(GetUnitInLine(!isPlayer), false);
        }
        else
        {
            ApplyEffectToUnits(GetUnitInLine(!isPlayer), false);
            RemoveEffectFromUnits(GetUnitInLine(isPlayer), true);
        }
    }
    private void ApplyEffectToUnits(List<Unit> units, bool isPlayer)
    {
        lineEffect.ApplyEffect(units, isPlayer);
    }

    private void RemoveEffectFromUnits(List<Unit> units, bool isPlayer)
    {
        foreach (var unit in units)
        {
          //  unit.ResetToBaseStats();
        }
    }
    
    public void AddUnitToColumn(Unit unit, bool isPlayer)
    {
        if (isPlayer)
        {
            playerUnits.Add(unit);
            if (IsPlayerPossession())
            {
                lineEffect.ApplyEffect(new List<Unit> { unit }, true);
            }
        }
        else
        {
            aIUnits.Add(unit);
            if (!IsPlayerPossession())
            {
                lineEffect.ApplyEffect(new List<Unit> { unit }, false);
            }
        }
    }

    public void RemoveUnitFromColumn(Unit unit, bool isPlayer)
    {
        if (isPlayer)
        {
            playerUnits.Remove(unit);
        }
        else
        {
            aIUnits.Remove(unit);
        }
    }

    private List<Unit> GetUnitInLine(bool isPlayer)
    {
        aIUnits = new List<Unit>();
        playerUnits = new List<Unit>();
        
        switch (index)
        {
            case 0:
                aIUnits = isPlayer ? gridManager.left : gridManager.IAleft;
                break;
            case 1:
                aIUnits = isPlayer ? gridManager.middle : gridManager.IAmiddle;
                break;
            case 2:
                aIUnits = isPlayer ? gridManager.right : gridManager.IAright;
                break;
        }

        return aIUnits;
    }
}