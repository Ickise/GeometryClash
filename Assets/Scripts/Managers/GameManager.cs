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
   private AIProfileData data;
   
   [SerializeField, Header("Profil UI")] 
   private TMP_Text enemyName;
   [SerializeField]private Image enemyLogo;
   [SerializeField]private TMP_Text playerName;
   [SerializeField]private Image playerLogo;
   
   [ Header("EndMenu")]
   [SerializeField] private GameObject endPanel;
   [SerializeField] private TMP_Text winTxt;

   [SerializeField]private TMP_Text playerUserName;
   [SerializeField]private TMP_Text IAUserName;
   [SerializeField]private TMP_Text wallsDestroyedByPlayer;
   [SerializeField]private TMP_Text wallsDestroyedByIA;
   [SerializeField]private Image playerUserLogo;
   [SerializeField]private Image IAUserLogo;
   
   
   [SerializeField]private TMP_Text xpWonTxt;
   [SerializeField]private TMP_Text rankPointTxt;
   [SerializeField]private TMP_Text goldWonTtxt;
   [SerializeField]private GameObject watch;
   
   int lastMoney;
   
   

   private void Awake()
   {
      if (manager != null)
         Destroy(this);
      else manager = this;
   }

   public void ForceLoose()
   {
      GameOver();
   }
   
   private void SetInfos()
   {
      data = PlayerInfo.instance.currentOpponent;
      enemyName.text = data.currentName;
      enemyLogo.sprite = data.currentLogo;
      playerName.text = PlayerInfo.instance.playerName;
   }

   private void Start()
   {
      endPanel.SetActive(false); 
      pausePanel.SetActive(false); 
      if(PlayerInfo.instance&& PlayerInfo.instance.currentOpponent && InkManager.instance) SetInfos();
   }

   public void EndedGame()
   {
      if(GridManager.gridManager.enemyTower.FindAll(x => x.currentLife > 0).Count > GridManager.gridManager.playerTower.FindAll(x => x.currentLife > 0).Count) GameOver();
      else if(GridManager.gridManager.enemyTower.FindAll(x => x.currentLife > 0).Count < GridManager.gridManager.playerTower.FindAll(x => x.currentLife > 0).Count) GameOver(true);
      else GameOver(GridManager.gridManager.AllUnitsPlayer() > GridManager.gridManager.AllUnitsIa());
   }

   public void CheckTowers()
   {
      if(!GridManager.gridManager.enemyTower.Find(x => x.currentLife > 0))GameOver(true);
      else if(!GridManager.gridManager.enemyTower.Find(x => x.currentLife > 0))GameOver(false);
   }
   private void GameOver(bool win = false)
   {
      //Time.timeScale = 0;
      print(win ? "win" : "lose");
      endPanel.SetActive(true); 
      var xpPoint = win ? 25 : 5;
      xpWonTxt.text =xpPoint + "XP"; 
      
      var rank = win ? 25 : -25;
      xpWonTxt.text =rank + " Points"; 
      
      lastMoney = win ? 100 : 10;
      goldWonTtxt.text =lastMoney + "G"; 
      
      winTxt.text = win ? $"Win" : $"Defeat";
      playerUserName.text = PlayerInfo.instance.name;
      //playerUserName.text = PlayerInfo.instance;
      IAUserName.text = PlayerInfo.instance.currentOpponent.currentName;
      IAUserLogo.sprite = PlayerInfo.instance.currentOpponent.currentLogo;

      wallsDestroyedByIA.text = GridManager.gridManager.playerTower.FindAll(x => x.dead).Count.ToString();
      wallsDestroyedByPlayer.text = GridManager.gridManager.enemyTower.FindAll(x => x.dead).Count.ToString();
      PlayerInfo.instance.AddExperience(xpPoint);
      PlayerInfo.instance.AddRankXP(rank);
      PlayerInfo.instance.AddMoney(lastMoney);
   }

   public void WatchedAd()
   {
      watch.SetActive(false);
      PlayerInfo.instance.AddMoney(lastMoney);
      goldWonTtxt.text =lastMoney*2 + "G"; 
   }

   public void Reload()
   {
      SceneManager.LoadScene(0);
   }
   
   
}
