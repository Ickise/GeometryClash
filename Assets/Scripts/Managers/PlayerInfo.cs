using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public static PlayerInfo instance;
    public List<UnitScriptable> deck = new();
    public int money;
    public int currentLevel;
    public int experienceToNextLevel;
    public int currentExeperience;
    public string playerName = "PlayerName";
    public AIProfileData currentOpponent;
    
    private void Awake()
    {
        if(instance == null) PlayerInfo.instance = this;
        else Destroy(this);
        DontDestroyOnLoad(this);
        if(PlayerPrefs.HasKey("PlayerName")) playerName = PlayerPrefs.GetString("PlayerName");
        else PlayerPrefs.SetString("PlayerName", playerName);
        if(PlayerPrefs.HasKey("PlayerLevel")) currentLevel = PlayerPrefs.GetInt("PlayerLevel");
        else PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        if(PlayerPrefs.HasKey("Money")) money = PlayerPrefs.GetInt("Money");
    }

    private void NextLevel()
    {
        currentLevel++;
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        currentExeperience -= experienceToNextLevel;
        experienceToNextLevel *= 2;
        if (UIManager.manager) UIManager.manager.SetLevel();
        if(currentExeperience > experienceToNextLevel) NextLevel();
    }

    public void AddExperience(int newXP)
    {
        currentExeperience += newXP;
        if(currentExeperience > experienceToNextLevel) NextLevel();
    }

    public void AddMoney(int newMoney)
    {
        money += newMoney;
        PlayerPrefs.SetInt("Money", money);
    }
    
    [ContextMenu("testing")]

    private void test()
    {
        AddExperience(100);
    }
    
}
