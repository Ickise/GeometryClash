using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InkUI : MonoBehaviour
{
    [SerializeField] private Image radialImage;
    [SerializeField] private TextMeshProUGUI inkNumber;

    private int fillAmount;

    private float originalFill = 0f;

    private void Start()
    {
        inkNumber.text = "" + 0;
    }

    public void UpdateRadialImage(float time)
    {
        radialImage.fillAmount = time;

        if (radialImage.fillAmount >= 1)
        {
            radialImage.fillAmount = originalFill;
        }
    }

    public void UpdateInkNumber(int playerInk)
    {
        inkNumber.text = "" + playerInk;
    }
}