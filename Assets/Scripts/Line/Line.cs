using UnityEngine;

public class Line : MonoBehaviour
{
    [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
    [SerializeField] private SpriteRenderer logoSpriteRenderer;
    
    [SerializeField] private GameObject lockImage;

    [SerializeField] private int index;

    private IEffect lineEffect;

    private EffectManager effectManager;

    public bool testingIsPlayer;

    private void Start()
    {
        effectManager = EffectManager.instance;
        lineEffect = effectManager.columnEffects[index];
    }

    private void Update()
    {
        SetTarget(testingIsPlayer);

        SetInfo(effectManager.IsColumnRevealed(index));
    }

    private void SetTarget(bool isPlayer)
    {
        if (!effectManager.IsColumnRevealed(index)) return;

        backgroundSpriteRenderer.color = isPlayer ? Color.blue : Color.red;

        logoSpriteRenderer.color = isPlayer
            ? (lineEffect.AffectEnemy() ? Color.red : Color.blue)
            : (lineEffect.AffectEnemy() ? Color.blue : Color.red);
    }

    private void SetInfo(bool isRevealed)
    {
        if (isRevealed)
        {
            lockImage.SetActive(false);
        }
    }
}