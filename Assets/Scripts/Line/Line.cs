using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Line : MonoBehaviour
{
    [SerializeField] private Image imageBackground;
    [SerializeField] private Image imageLogo;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private GameObject line;
    [SerializeField] private Collider2D lineCollider2D;
    [SerializeField] private int index;

    public IEffect lineEffect { get; private set; }
    private EffectManager effectManager;
    private bool? lastControl;

    private void Start()
    {
        effectManager = EffectManager.instance;

        lineEffect = effectManager.columnEffects[index];
    }

    private void Update()
    {
        LinePosition();
        bool? currentControl = IsPlayerPossession();

        if (currentControl != lastControl)
        {
            if (lastControl.HasValue)
            {
                RemoveEffectFromUnits(lastControl.Value);
            }

            if (currentControl.HasValue)
            {
                ApplyEffectToUnits(currentControl.Value);
            }

            lastControl = currentControl;
        }

        SetTarget(currentControl);
        SetInfo(effectManager.IsColumnRevealed(index));
    }

    private void SetTarget(bool? isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        if (isPlayer.HasValue)
        {
            imageBackground.color = isPlayer.Value ? new Color32(115,140,237,255) : new Color32(237,115,115,255); 
            imageLogo.color = isPlayer.Value
                ? (lineEffect.AffectEnemy() ?new Color32(237,115,115,255) :new Color32(115,140,237,255))
                : (lineEffect.AffectEnemy() ? new Color32(115,140,237,255) : new Color32(237,115,115,255));
        }
        else
        {
            imageBackground.color = Color.gray;
            imageLogo.color = Color.gray;
        }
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
        line.transform.position =
            new Vector3(line.transform.position.x, Mathf.Clamp(line.transform.position.y, 1, 4.5f));
    }

    public bool? IsPlayerPossession()
    {
        if (line.transform.position.y > 2.5f)
        {
            return true;
        }

        if (line.transform.position.y < 2.5f)
        {
            return false;
        }

        return null;
    }

    private void ApplyEffectToUnits(bool isPlayer)
    {
        List<Unit> units =
            isPlayer ? effectManager.GetPlayerUnitsInColumn(index) : effectManager.GetAIUnitsInColumn(index);
        effectManager.ApplyEffectOnUnits(units, isPlayer, lineEffect);
    }

    private void RemoveEffectFromUnits(bool isPlayer)
    {
        List<Unit> units =
            isPlayer ? effectManager.GetPlayerUnitsInColumn(index) : effectManager.GetAIUnitsInColumn(index);
        effectManager.RemoveEffectFromUnits(units, isPlayer, lineEffect);
    }
}