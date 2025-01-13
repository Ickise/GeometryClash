using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InkUI : MonoBehaviour
{
    [SerializeField, Header("References")] private Image radialImage;
    [SerializeField] private TextMeshProUGUI inkNumber;

    public void UpdateRadialImage(float time, float duration)
    {
        float initialFill = 0f;

        radialImage.fillAmount = time / duration;

        if (radialImage.fillAmount >= 1)
        {
            radialImage.fillAmount = initialFill;
        }
    }

    public void UpdateInkNumber(int playerInk)
    {
        inkNumber.text = "" + playerInk;
    }
}