using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private int initialTime;
    [SerializeField] private Image timerImg;
    [SerializeField] private TMP_Text timerTxt;
    private float time;

    private void Update()
    {
        time += Time.deltaTime;
        var currentTime = (initialTime - time);
        if(currentTime/initialTime <=0) return;
        timerImg.fillAmount =  currentTime / initialTime;
        int minutes = Mathf.FloorToInt(currentTime / 60F);
        int seconds = Mathf.FloorToInt(currentTime- minutes * 60);
        timerTxt.text = $"{minutes:0}:{seconds:00}";
    }
}
