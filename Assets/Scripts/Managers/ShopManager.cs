using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShopManager : MonoBehaviour
{
   public List<UnitScriptable> possibleUnits = new();
   public List<CardUnit> currentShop = new();
   [SerializeField] private Transform shopTransform;
   [SerializeField] private CardUnit cardPrefab;
   [SerializeField] private int maxCards = 5;
   
   private void Start()
   {
      if (PlayerInfo.instance) possibleUnits = PlayerInfo.instance.deck;
      UpdateShop();
   }
   private void UpdateShop()
   {
      foreach (var unit in possibleUnits)
      {
         var current = Instantiate(cardPrefab, shopTransform);
         currentShop.Add(current);
         current.SetInfo(unit);
      }
   }
}

