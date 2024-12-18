using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
   public static GameManager manager;
   [SerializeField] private GameObject pausePanel;
   [SerializeField] private GameObject endPanel;

   private void Awake()
   {
      if (manager != null)
         Destroy(this);
      else manager = this;
   }

   private void Start()
   {
      endPanel.SetActive(false); 
      pausePanel.SetActive(false); 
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
