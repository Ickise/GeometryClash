using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUp : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text current;
    [SerializeField] private TMP_Text rarity;
    [SerializeField] private Image logo;
    [SerializeField] private Slider level;

    private void Start()
    {
        if(PlayerInfo.instance.newLevel) LevelingUp();
        else if (PlayerInfo.instance.newRank) LevelingUp(true);
        else panel.SetActive(false);
    }

    private void LevelingUp(bool rank = false)
    {
        ShopMenuManager.manager.LevelReward(rank);
        panel.SetActive(true);
        title.text = !rank ? "Level Up !" : "New Rank !";
        current.text = rank
            ? $"Current rank is {PlayerInfo.instance.currentRank}"
            : $"Current level is {PlayerInfo.instance.currentLevel}";
        level.value = rank
            ? (float)PlayerInfo.instance.currentRankExperience / PlayerInfo.instance.experienceToNextRank
            : (float) PlayerInfo.instance.currentExperience / PlayerInfo.instance.experienceToNextLevel;
        if(!rank)
        {
            if (PlayerInfo.instance.currentLevel % 10 == 0)
            {
                logo.color = new Color32(255, 189, 54, 255);
                rarity.text = "Legendary";
            }
            else if(PlayerInfo.instance.currentLevel % 5 == 0)
            {
                logo.color = new Color32(214, 96, 255, 255);
                rarity.text = "Epic";
            }
            else
            {
                logo.color = new Color32(150, 150, 150, 255);
                rarity.text = "Normal";
            }
            PlayerInfo.instance.newLevel = false;
        }
        else
        {
            logo.color = new Color32(255, 189, 54, 255);
            rarity.text = "Legendary";
            PlayerInfo.instance.newRank = false;
        }
        rarity.color = logo.color;
    }
}
