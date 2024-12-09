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
      var originalValue = currentShop.Count;
      for (int i = 0; i < maxCards - originalValue; i++)
      {
         var current = Instantiate(cardPrefab, shopTransform);
         current.SetInfo(possibleUnits[Random.Range(0, possibleUnits.Count)]);
         currentShop.Add(current);
      }
   }
}

