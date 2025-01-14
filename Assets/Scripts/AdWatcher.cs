using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AdWatcher : MonoBehaviour
{
    [SerializeField] private Image shower;
    [SerializeField] private TMP_Text txt;
    [SerializeField] private Image timerImage;
    [SerializeField] private TMP_Text timerTxt;
    [SerializeField] private List<Ad> ads;
    private Ad current;
    private float timer;

    private void Start()
    {
        shower.gameObject.SetActive(false);
    }

    [ContextMenu("show Ad")]
    public void ShowAd()
    {
        shower.gameObject.SetActive(true);
        timerImage.GetComponent<Button>().interactable = false;
         current = ads[Random.Range(0, ads.Count)];
        txt.text = $"Download {current.name} NOW !";
        shower.sprite = current.img;
        timer = current.time;
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.unscaledDeltaTime; 
            timerImage.fillAmount = timer/current.time;
            timerTxt.text = Math.Round(timer).ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            timerTxt.text = "X";
            timerImage.GetComponent<Button>().interactable = true;
        }
    }

    public void ClaimReward()
    {
        if (GameManager.manager) GameManager.manager.WatchedAd();
        else if (PlayerInfo.instance)
        {
            PlayerInfo.instance.AddMoney(100);
            if(UIManager.manager) UIManager.manager.UpdateMoney();
        }
    }
}

[Serializable]
public struct Ad
{
    public Sprite img;
    public string name;
    public int time;
}
