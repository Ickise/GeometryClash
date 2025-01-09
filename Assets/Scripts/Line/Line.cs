using UnityEngine;
using System.Collections.Generic;

public class Line : MonoBehaviour
{
    [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
    [SerializeField] private SpriteRenderer logoSpriteRenderer;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private GameObject line;
    [SerializeField] private Collider2D lineCollider2D;
    [SerializeField] private int index;

    private IEffect lineEffect;
    private EffectManager effectManager;
    private bool lastControl;

    private void Start()
    {
        effectManager = EffectManager.instance;
        lineEffect = effectManager.columnEffects[index];
        lastControl = IsPlayerPossession();
        ApplyEffectToUnits(lastControl);
    }

    private void Update()
    {
        LinePosition();
        bool currentControl = IsPlayerPossession();

        if (currentControl != lastControl)
        {
            RemoveEffectFromUnits(lastControl);
            ApplyEffectToUnits(currentControl);
            lastControl = currentControl;
        }

        SetTarget(currentControl);
        SetInfo(effectManager.IsColumnRevealed(index));
    }

    private void SetTarget(bool isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        backgroundSpriteRenderer.color = isPlayer ? Color.blue : Color.red;
        logoSpriteRenderer.color = isPlayer ? (lineEffect.AffectEnemy() ? Color.red : Color.blue) : (lineEffect.AffectEnemy() ? Color.blue : Color.red);
    }

    private void SetInfo(bool isRevealed)
    {
        if (isRevealed)
        {
            lockImage.SetActive(false);
        }
    }

    private void LinePosition()
    {
        line.transform.position = new Vector3(line.transform.position.x, Mathf.Clamp(line.transform.position.y, 1, 4.5f));
    }

    private bool IsPlayerPossession()
    {
        return line.transform.position.y > 2.5f;
    }

    private void ApplyEffectToUnits(bool isPlayer)
    {
        List<Unit> units = isPlayer ? effectManager.GetPlayerUnitsInColumn(index) : effectManager.GetAIUnitsInColumn(index);
        effectManager.ApplyEffectOnUnits(units, isPlayer, lineEffect);
    }
    
    private void RemoveEffectFromUnits(bool isPlayer)
    {
        List<Unit> units = isPlayer ? effectManager.GetPlayerUnitsInColumn(index) : effectManager.GetAIUnitsInColumn(index);
        effectManager.RemoveEffectFromUnits(units, isPlayer, lineEffect);
    }
}