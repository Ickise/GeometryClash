using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopElement : MonoBehaviour
{
    [SerializeField] private Image logo;
    [SerializeField] private TMP_Text rarityText;
    [SerializeField] private TMP_Text priceTxt;
    private ShopElementScriptable info;
    private bool oneTime;
    public void SetInfo(ShopElementScriptable data)
    {
        info = data;
        oneTime = data.oneTime;
        rarityText.text = data.isChest ? data.rarity.ToString() : data.addRessource + " Gold";
        logo.sprite = data.sprite;
        var ressource = data.trueMoney ? "$" : "G";
        priceTxt.text = data.price.ToString() + ressource;
       if(data.isChest) logo.color = data.rarity switch
        {
            rarity.normal => new  Color32(150, 150, 150,255),
            rarity.rare => new  Color32(54, 230, 255,255),
            rarity.epic => new  Color32(214, 96, 255,255),
            rarity.legendary =>new  Color32(255, 189, 54,255),
            _ => throw new ArgumentOutOfRangeException()
        };
        priceTxt.color = data.trueMoney ? Color.green : Color.black;
    }

    public void Buy()
    {
        if(!PlayerInfo.instance || !ShopMenuManager.manager) return;
        if(PlayerInfo.instance.money < info.price) return;


        if (!info.isChest) PlayerInfo.instance.AddMoney(info.addRessource);
        else
        {
            ShopMenuManager.manager.chestPanel.SetActive(true);
            ShopMenuManager.manager.chestOpen.level = info.rarity;
            ShopMenuManager.manager.chestOpen.Set(info.sprite);
        }
        
        if (oneTime) ShopMenuManager.manager.RemoveObject(info);
        if(!info.trueMoney)PlayerInfo.instance.AddMoney(-info.price);
        if(UIManager.manager) UIManager.manager.UpdateMoney();
        if (oneTime) Destroy(gameObject);
    }
}
