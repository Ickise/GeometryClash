using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
   public static GameManager manager;
   [SerializeField] private GameObject pausePanel;
   [SerializeField] private GameObject endPanel;
   private AIProfileData data;
   
   [SerializeField, Header("Profil UI")] 
   private TMP_Text enemyName;
   [SerializeField]private Image enemyLogo;
   [SerializeField]private TMP_Text playerName;
   [SerializeField]private Image playerLogo;

   private void Awake()
   {
      if (manager != null)
         Destroy(this);
      else manager = this;
   }
   
   
   private void SetInfos()
   {
      data = PlayerInfo.instance.currentOpponent;
      enemyName.text = data.aiNameProfile;
      playerName.text = PlayerInfo.instance.playerName;
   }

   private void Start()
   {
      endPanel.SetActive(false); 
      pausePanel.SetActive(false); 
      if(PlayerInfo.instance&& PlayerInfo.instance.currentOpponent) SetInfos();
   }

   public void CheckTowers()
   {
      foreach (var tower in GridManager.gridManager.enemyTower)
      {
         if(tower.currentLife > 0) break;
         GameOver(true);
      }
      foreach (var tower in GridManager.gridManager.playerTower)
      {
         if(tower.currentLife > 0) break;
         GameOver(false);
      }
   }
   private void GameOver(bool win = false)
   {
      print(win ? "win" : "lose");
      endPanel.SetActive(true); 
   }

   public void Reload()
   {
      SceneManager.LoadScene(0);
   }
   
   
}
