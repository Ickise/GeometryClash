using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public static PlayerInfo instance;
    public List<UnitScriptable> deck = new();
    public int money;
    private void Awake()
    {
        if(instance == null) PlayerInfo.instance = this;
        else Destroy(this);
        DontDestroyOnLoad(this);
    }
    
}
