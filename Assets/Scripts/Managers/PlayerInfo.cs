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
    }

    private void NextLevel()
    {
        currentLevel++;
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
    
    
    [ContextMenu("testing")]

    private void test()
    {
        AddExperience(100);
    }
    
}
