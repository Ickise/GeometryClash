using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyTxt;

    private void Start()
    {
        UpdateMoney();
    }

    private void UpdateMoney()
    {
        moneyTxt.text = PlayerInfo.instance.money >  9999 ? $"9999+ $" :$"{PlayerInfo.instance.money} $";
    }
}
