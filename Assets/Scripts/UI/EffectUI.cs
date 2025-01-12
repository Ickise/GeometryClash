using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EffectUI : MonoBehaviour
{
    [SerializeField, Header("References")] private List<Image> radialImages;

    private float time;

    private void Update()
    {
        time += Time.deltaTime;

        UpdateRadialImages(time);
    }

    public void UpdateRadialImages(float time)
    {
        float elapsedTime = time;
        float initialFill = 0f;

        foreach (var radialImage in radialImages)
        {
            radialImage.fillAmount = initialFill;
        }

        for (int i = 0; i < radialImages.Count; i++)
        {
            if (elapsedTime < EffectManager.instance.effectActivationTimes[i])
            {
                radialImages[i].fillAmount = elapsedTime / EffectManager.instance.effectActivationTimes[i];
                break;
            }
            else
            {
                radialImages[i].fillAmount = 1;
                elapsedTime -= EffectManager.instance.effectActivationTimes[i];
            }
            
            if (radialImages[radialImages.Count - 1].fillAmount == 1)
            {
                Destroy(gameObject);
            }
        }
    }
}