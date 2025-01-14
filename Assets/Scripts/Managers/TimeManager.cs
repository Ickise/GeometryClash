using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private int initialTime ;
    [SerializeField] private float firstTriggerTime;
    [SerializeField] private float secondTriggerTime;
    [SerializeField] private float lastTriggerTime;

    [SerializeField] private Image timerImg;
    [SerializeField] private TMP_Text timerTxt;

    private float time;
    private bool moreTime;

    private void Update()
    {
        time += Time.deltaTime;
        var currentTime = (initialTime - time);
        if (currentTime / initialTime <= 0)
        {
            if (moreTime) GameManager.manager.EndedGame();
            else time -= 60;
        }
        else
        {
            timerImg.fillAmount = currentTime / initialTime;
            int minutes = Mathf.FloorToInt(currentTime / 60f);
            int seconds = Mathf.FloorToInt(currentTime - minutes * 60);
            timerTxt.text = $"{minutes:0}:{seconds:00}";
        }
    }
}