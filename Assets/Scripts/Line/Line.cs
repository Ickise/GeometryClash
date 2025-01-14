using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Line : MonoBehaviour
{
    public IEffect lineEffect { get; private set; }

    [SerializeField, Header("References")] private Image imageBackground;
    [SerializeField] private Image imageLogo;
    [SerializeField] private GameObject disabledGameObject;
    [SerializeField] private Collider2D lineCollider;
    [SerializeField] private GameObject line;
    [SerializeField] private EffectBar effectBar;

    [SerializeField, Header("Settings")] private int index;

    [SerializeField] private Color32 playerBackgroundColor = new Color32(115, 140, 237, 180);
    [SerializeField] private Color32 nullBackgroundColor = new Color32(128, 128, 128, 180);
    [SerializeField] private Color32 aiBackgroundColor = new Color32(237, 115, 115, 180);
    [SerializeField] private Color32 playerLogoColor = new Color32(115, 140, 237, 150);
    [SerializeField] private Color32 aiLogoColorColor = new Color32(237, 115, 115, 150);
    [SerializeField] private Color32 nullLogoColorColor = new Color32(128, 128, 128, 150);

    private EffectManager effectManager;

    private bool? lastControl;
    private bool playerUnitTouching = false;
    private bool nonPlayerUnitTouching = false;

    private void Start()
    {
        effectManager = EffectManager.instance;

        lineEffect = effectManager.columnEffects[index];
    }

    private void Update()
    {
        bool? currentControl = effectBar.IsPlayerPossession();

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

        SetTarget(effectBar.IsPlayerPossession());
        SetInfo(effectManager.IsColumnRevealed(index));
    }

    private void SetTarget(bool? isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        if (isPlayer.HasValue)
        {
            imageBackground.color = isPlayer.Value ? playerBackgroundColor : aiBackgroundColor;
            imageLogo.color = isPlayer.Value
                ? (lineEffect.AffectEnemy() ? aiLogoColorColor : playerLogoColor)
                : (lineEffect.AffectEnemy() ? playerLogoColor : aiLogoColorColor);
        }
        else
        {
            imageBackground.color = nullBackgroundColor;
            imageLogo.color = nullLogoColorColor;
        }
    }

    private void SetInfo(bool isRevealed)
    {
        if (isRevealed)
        {
            disabledGameObject.SetActive(false);

            imageLogo.sprite = lineEffect.GetEffectIcon();
        }
    }

  /*  private void OnTriggerStay2D(Collider2D other)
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

            var unitCollider = unit.GetComponent<Collider2D>();
            var unitPosition = unitCollider.bounds.center;
            var unitHeight = unitCollider.bounds.size.y;

            float offsetY = unit.isPlayer ? unitHeight / 2 : -unitHeight / 2;
            Vector2 newLocalPosition = new Vector2(line.transform.localPosition.x, unitPosition.y + offsetY - transform.position.y);

            line.transform.localPosition = newLocalPosition;
            lineCollider.offset = new Vector2(lineCollider.offset.x, newLocalPosition.y);

            line.transform.localPosition = new Vector2(line.transform.localPosition.x, Mathf.Clamp(line.transform.localPosition.y, -3f, 3f));
            lineCollider.offset = new Vector2(lineCollider.offset.x, Mathf.Clamp(lineCollider.offset.y, -3f, 3f));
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
*/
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