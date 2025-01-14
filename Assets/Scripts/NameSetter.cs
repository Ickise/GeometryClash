using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class NameSetter : MonoBehaviour
{
   [SerializeField] TMP_InputField inputField;

   private void Start()
   {
      SetInfoUI();
   }

   private void SetInfoUI()
   {
      inputField.placeholder.GetComponent<TextMeshProUGUI>().text = $"Change name, current is {PlayerInfo.instance.playerName}";
      inputField.text = "";
   }

   public void SetInfo()
   {
      PlayerInfo.instance.playerName = inputField.text;
      PlayerPrefs.SetString("PlayerName", inputField.text);
      UIManager.manager.SetName();
      SetInfoUI();
   }

   public void Reset()
   {
      PlayerPrefs.DeleteAll();
      var newName = $"Player{Random.Range(12, 156)}";
      PlayerInfo.instance.playerName = newName;
      PlayerPrefs.SetString("PlayerName", newName);
      UIManager.manager.SetName();
      SetInfoUI();
      PlayerInfo.instance.deck = null;
      PlayerInfo.instance.currentExperience = 0;
      PlayerInfo.instance.currentLevel = 1;
      PlayerInfo.instance.currentRank = 1;
      PlayerInfo.instance.experienceToNextLevel = 10;
      PlayerInfo.instance.money = 1000;
      UIManager.manager.SetLevel();
      UIManager.manager.UpdateMoney();
      DeckManager.Deck.Reset();
      if (PlayerInfo.instance.deck != null) PlayerInfo.instance.deck.Clear();
      PlayerPrefs.SetInt("PlayerLevel", 1 );
      foreach (var unit in CollectionLibrary.manager.allUnits)
      {
         unit.number =unit.alwaysUnlocked ? 1: 0;
         unit.needForLevel = 10;
         unit.currentLevel = 1;
         unit.isUnlocked = unit.alwaysUnlocked;
      }
   }
}


