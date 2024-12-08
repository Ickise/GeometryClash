using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private int initialTime;
    [SerializeField] private float firstTriggerTime;
    [SerializeField] private float secondTriggerTime;
    [SerializeField] private float lastTriggerTime;

    [SerializeField] private Image timerImg;
    [SerializeField] private TMP_Text timerTxt;

    private UnityEvent firstEffect = new UnityEvent();
    private UnityEvent secondEffect = new UnityEvent();
    private UnityEvent lastEffect = new UnityEvent();

    private bool hasTriggeredFirstEffect;
    private bool hasTriggeredSecondEffect;
    private bool hasTriggeredLastEffect;

    private float time;

    private void Update()
    {
        time += Time.deltaTime;
        var currentTime = (initialTime - time);
        if (currentTime / initialTime <= 0) return;
        timerImg.fillAmount = currentTime / initialTime;
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime - minutes * 60);
        timerTxt.text = $"{minutes:0}:{seconds:00}";
        
        //provisoire pour que ça soit fonctionnel
        hasTriggeredFirstEffect =
            ConditionToTriggerEffect(hasTriggeredFirstEffect, firstTriggerTime, firstEffect, currentTime);
        hasTriggeredSecondEffect =
            ConditionToTriggerEffect(hasTriggeredSecondEffect, secondTriggerTime, secondEffect, currentTime);
        hasTriggeredLastEffect =
            ConditionToTriggerEffect(hasTriggeredLastEffect, lastTriggerTime, lastEffect, currentTime);
    }

    private bool ConditionToTriggerEffect(bool hasTriggered, float timeToTrigger, UnityEvent eventToTrigger,
        float timeToAchieve)
    {
        if (!hasTriggered && timeToAchieve <= timeToTrigger)
        {
            TriggerEffect(eventToTrigger);
            hasTriggered = true;
        }

        return hasTriggered;
    }

    private void TriggerEffect(UnityEvent eventToTrigger)
    {
        //eventToTrigger.AddListener(); affecter les events autre part pour garder le Single responsability
        Debug.Log("hey");
        eventToTrigger.Invoke();
    }
}