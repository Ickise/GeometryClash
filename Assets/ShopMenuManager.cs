using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ShopMenuManager : MonoBehaviour
{
    [SerializeField] private List<ShopElementScriptable> toBuy;
    [SerializeField] private ShopElement prefab;
    [SerializeField] private Transform gold;
    [SerializeField] private Transform chest;
    public static ShopMenuManager manager;
    public GameObject chestPanel;
    public OpenChestPanel chestOpen;

    private void Awake()
    {
        if (manager == null) manager = this;
    }

    void Start()
    {
        Instantiate();
        if (PlayerInfo.instance.newRank)
        {
            chestPanel.SetActive(true);
            chestOpen.level = rarity.legendary;
        }
        if (PlayerInfo.instance.newLevel)
        {
            if(PlayerInfo.instance.currentLevel % 10 != 0)
            {
                chestPanel.SetActive(true);
                chestOpen.level = rarity.legendary;
            }
            else if(PlayerInfo.instance.currentLevel % 5 != 0)
            {
                chestPanel.SetActive(true);
                chestOpen.level = rarity.epic;
            }
            else
            {
                chestPanel.SetActive(true);
                chestOpen.level = rarity.normal;
            }
        }
        
    }

    // Update is called once per frame
    void Instantiate()
    {
        foreach (var elem in toBuy)
        {
            var current = Instantiate(prefab, elem.isChest ? chest : gold);
            current.SetInfo(elem);
        }
    }

    public void RemoveObject(ShopElementScriptable elem)
    {
        if(!toBuy.Contains(elem)) return;
        toBuy.Remove(elem);
    }
    
    
    
}
