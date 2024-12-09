using System.Collections;
using TMPro;
using UnityEngine;

public class EffectUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI effectAnnouncement;
    [SerializeField] private TextMeshProUGUI[] effectNames;

    [SerializeField, Header("InkManager Settings")]
    private float fadeDuration = 1f;

    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private int repeatCount = 3;

    private int currentCount;

    public void UpdateEffectAnnouncement(IEffect effect, int columnIndex)
    {
        if (currentCount < repeatCount)
        {
            currentCount++;
            effectAnnouncement.text = $"L'effet {effect.GetType().Name} est activé dans la colonne {columnIndex}";
            StartCoroutine(ShowEffectAnnouncement());
        }
    }

    public void UpdateEffectNames(string effectName, int selectedEffect)
    {
        effectNames[selectedEffect].text = effectName;
    }

    private IEnumerator ShowEffectAnnouncement()
    {
        yield return StartCoroutine(FadeText(true));
        yield return new WaitForSeconds(displayDuration);
        yield return StartCoroutine(FadeText(false));
    }

    private IEnumerator FadeText(bool fadeIn)
    {
        float elapsedTime = 0f;
        Color effectAnnouncementColor = effectAnnouncement.color;
        effectAnnouncementColor.a = fadeIn ? 0f : 1f; //si vrai = 0f pour faire un fade in 
        effectAnnouncement.color = effectAnnouncementColor;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            effectAnnouncementColor.a =
                Mathf.Clamp01(fadeIn
                    ? elapsedTime / fadeDuration
                    : 1f - (elapsedTime / fadeDuration)); //si vrai = elapsedTime / fadeDuration  pour faire un fade in
            effectAnnouncement.color = effectAnnouncementColor;
            yield return null;
        }
    }
}