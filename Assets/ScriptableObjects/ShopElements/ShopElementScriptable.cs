using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Chest", menuName = "ScriptableObjects/Shop Element")]
public class ShopElementScriptable : ScriptableObject
{
   public bool isChest;
   public bool trueMoney;
   public bool oneTime;
   public int price;
   public int addRessource;
   public Sprite sprite;
   public rarity rarity;
}
