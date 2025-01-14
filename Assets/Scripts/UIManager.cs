using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyTxt;
    [SerializeField] private TMP_Text playerName;
    
    
    [SerializeField] private Slider xpSlider;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text levelText;
    
    
    [SerializeField] private Image rankXP;
    [SerializeField] private TMP_Text rankXPText;
    [SerializeField] private TMP_Text rankText;

    public static UIManager manager;
    private void Awake()
    {
        if (manager == null) manager = this;
    }

    private void Start()
    {
        UpdateMoney();
        SetLevel();
        SetName();
    }

    public void UpdateMoney()
    {
        moneyTxt.text = PlayerInfo.instance.money >  9999 ? $"9999+ $" :$"{PlayerInfo.instance.money} $";
    }

    public void SetName()
    {
        playerName.text = PlayerInfo.instance.playerName;
        
    }

    public void SetLevel()
    {
        var instance = PlayerInfo.instance;
        xpSlider.maxValue = instance.experienceToNextLevel;
        xpSlider.value = instance.currentExperience;
        xpText.text = $"{instance.currentExperience} / {instance.experienceToNextLevel}";
        levelText.text = $"{instance.currentLevel}";
        
        rankXP.fillAmount = (float)instance.currentRankExperience/instance.experienceToNextRank;
        rankXPText.text = $"{instance.currentRankExperience} / {instance.experienceToNextRank}";
        rankText.text = $"{instance.currentRank}";
    }
}
