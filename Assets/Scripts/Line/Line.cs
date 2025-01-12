using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Line : MonoBehaviour
{
    [SerializeField] private Image imageBackground;
    [SerializeField] private Image imageLogo;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private Collider2D lineCollider;
    [SerializeField] private GameObject line;
    [SerializeField] private int index;

    public IEffect lineEffect { get; private set; }
    private EffectManager effectManager;
    private GridManager gridManager;
    private bool? lastControl;

    private bool playerUnitTouching = false;
    private bool nonPlayerUnitTouching = false;

    private void Start()
    {
        effectManager = EffectManager.instance;
        gridManager = GridManager.gridManager;

        lineEffect = effectManager.columnEffects[index];
    }

    private void Update()
    {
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

        SetTarget(IsPlayerPossession());
        SetInfo(effectManager.IsColumnRevealed(index));
    }

    private void SetTarget(bool? isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        if (isPlayer.HasValue)
        {
            imageBackground.color = isPlayer.Value ? new Color32(115, 140, 237, 255) : new Color32(237, 115, 115, 255);
            imageLogo.color = isPlayer.Value
                ? (lineEffect.AffectEnemy() ? new Color32(237, 115, 115, 150) : new Color32(115, 140, 237, 150))
                : (lineEffect.AffectEnemy() ? new Color32(115, 140, 237, 150) : new Color32(237, 115, 115, 150));
        }
        else
        {
            imageBackground.color = Color.gray;
            imageLogo.color = new Color32(128, 128, 128, 150);
        }
    }

    private void SetInfo(bool isRevealed)
    {
        if (isRevealed)
        {
            lockImage.SetActive(false);
            imageLogo.sprite = lineEffect.GetEffectIcon();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        Unit unit = other.GetComponent<Unit>();

        if (unit != null)
        {
            switch (unit.isPlayer)
            {
                case true:
                    playerUnitTouching = true;
                    break;
                case false:
                    nonPlayerUnitTouching = true;
                    break;
            }

            if (playerUnitTouching && nonPlayerUnitTouching)
            {
                return;
            }

            var step = unit.squadSpeed * Time.deltaTime;

            line.transform.localPosition = Vector2.MoveTowards(line.transform.localPosition,
                new Vector2(line.transform.localPosition.x, unit.isPlayer ? 10 : -10), step);

            line.transform.localPosition =
                new Vector2(line.transform.localPosition.x, Mathf.Clamp(line.transform.localPosition.y, -3.5f, 3.5f));

            lineCollider.offset = Vector2.MoveTowards(lineCollider.offset,
                new Vector2(lineCollider.offset.x, unit.isPlayer ? 10 : -10), step);

            lineCollider.offset =
                new Vector2(lineCollider.offset.x, Mathf.Clamp(lineCollider.offset.y, -3.5f, 3.5f));
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Unit unit = other.GetComponent<Unit>();

        if (unit != null)
        {
            if (unit.isPlayer)
            {
                playerUnitTouching = false;
            }
            else
            {
                nonPlayerUnitTouching = false;
            }
        }
    }

    public bool? IsPlayerPossession()
    {
        switch (lineCollider.offset.y)
        {
            case < 0f:
                return false;
            case > 0:
                return true;
            case 0:
                return null;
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