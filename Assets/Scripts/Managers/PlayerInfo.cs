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
    public int maxRankEver;
    public int experienceToNextLevel;
    public int currentExperience;
    public bool newRank;
    public bool newLevel;
    
    
    public int currentRank;
    public int experienceToNextRank;
    public int currentRankExperience;
    
    
    public string playerName = "PlayerName";
    public AIProfileData currentOpponent;
    
    private void Awake()
    {
        if(instance == null) PlayerInfo.instance = this;
        else Destroy(this);
        DontDestroyOnLoad(this);
        
        
        if(PlayerPrefs.HasKey("PlayerName")) playerName = PlayerPrefs.GetString("PlayerName");
        else PlayerPrefs.SetString("PlayerName", playerName);
        
        
        
        
        if(PlayerPrefs.HasKey("PlayerRank")) currentRank = PlayerPrefs.GetInt("PlayerRank");
        else PlayerPrefs.SetInt("PlayerRank", currentRank);
        
        if(PlayerPrefs.HasKey("currentRankExperience")) currentRankExperience = PlayerPrefs.GetInt("currentRankExperience");
        else PlayerPrefs.SetInt("currentRankExperience", currentRankExperience);
        
        if(PlayerPrefs.HasKey("experienceToNextRank")) experienceToNextRank = PlayerPrefs.GetInt("experienceToNextRank");
        else PlayerPrefs.SetInt("experienceToNextRank", experienceToNextRank);
        
        if(PlayerPrefs.HasKey("maxRankEver")) maxRankEver = PlayerPrefs.GetInt("maxRankEver");
        
        
        
        
        if(PlayerPrefs.HasKey("PlayerLevel")) currentLevel = PlayerPrefs.GetInt("PlayerLevel");
        else PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        
        if(PlayerPrefs.HasKey("currentExperience")) currentExperience = PlayerPrefs.GetInt("currentExperience");
        else PlayerPrefs.SetInt("currentExperience", currentExperience);
        
        if(PlayerPrefs.HasKey("experienceToNextLevel")) experienceToNextLevel = PlayerPrefs.GetInt("experienceToNextLevel");
        else PlayerPrefs.SetInt("experienceToNextLevel", experienceToNextLevel);
        
        
        
        
        if(PlayerPrefs.HasKey("Money")) money = PlayerPrefs.GetInt("Money");
        
        
    }

    private void NextLevel()
    {
        currentLevel++;
        newLevel = true;
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        currentExperience -= experienceToNextLevel;
        experienceToNextLevel = currentLevel * 10;
        if (UIManager.manager) UIManager.manager.SetLevel();
        if(currentExperience > experienceToNextLevel) NextLevel();
    }
    
    private void NextRank()
    {
        currentRank++;
        if (currentRank > maxRankEver)
        {
            maxRankEver = currentRank;
            PlayerPrefs.SetInt("maxRankEver", maxRankEver);
            newRank = true;
        }
        PlayerPrefs.SetInt("PlayerRank", currentRank);
        currentRankExperience -= experienceToNextRank;
        experienceToNextRank *= 5;
        PlayerPrefs.SetInt("experienceToNextRank", experienceToNextRank);
        PlayerPrefs.SetInt("currentRankExperience", currentRankExperience);
        if (UIManager.manager) UIManager.manager.SetLevel();
        if(currentRankExperience > experienceToNextRank) NextRank();
    }
    
    private void PreviousRank()
    {
        currentLevel--;
        PlayerPrefs.SetInt("PlayerRank", currentRank);
        currentRankExperience += experienceToNextRank;
        experienceToNextRank /= 5;
        PlayerPrefs.SetInt("experienceToNextRank", experienceToNextRank);
        PlayerPrefs.SetInt("currentRankExperience", currentRankExperience);
        if (UIManager.manager) UIManager.manager.SetLevel();
        if(currentRankExperience < 0) PreviousRank();
    }

    public void AddExperience(int newXP)
    {
        currentExperience += newXP;
        PlayerPrefs.SetInt("currentExperience", currentExperience);
        if(currentExperience > experienceToNextLevel) NextLevel();
    }
    
    public void AddRankXP(int newXP)
    {
        currentRankExperience += newXP;
        PlayerPrefs.SetInt("currentRankExperience", currentRankExperience);
        if(currentRankExperience > experienceToNextRank) NextRank();
        if(currentRankExperience < 0) PreviousRank();
    }

    public void AddMoney(int newMoney)
    {
        money += newMoney;
        PlayerPrefs.SetInt("Money", money);
    }
    
    
}
