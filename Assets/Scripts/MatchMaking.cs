using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class MatchMaking : MonoBehaviour
{
   [Header("General Infos")]
   [SerializeField] private Image loadingCircle;
   private float timeToWait;
   private bool matchFound;
   [SerializeField] private float timeToWaitMin;
   [SerializeField] private float timeToWaitMax;
   [SerializeField] private Image foundText;
   [SerializeField] private Button btn;
   [SerializeField] private float offset = 1000;
   [SerializeField] private List<AIProfileData> possibilities; 
    private AIProfileData chosen;
   [SerializeField] string sceneName = "proto";   
    
    [Header("Enemy Info UI")]
   [SerializeField] private TMP_Text enemyName;
   [SerializeField] private TMP_Text enemyLevel;
   [SerializeField] private TMP_Text enemyRank;
   [SerializeField] private Image enemyProfil;
   
   [Header("Player Info UI")]
   [SerializeField] private TMP_Text playerName;
   [SerializeField] private TMP_Text playerLevel;
   [SerializeField] private TMP_Text playerRank;

   private void Start()
   {
      playerName.text = PlayerInfo.instance.playerName;
      playerLevel.text = "Level " +PlayerInfo.instance.currentLevel.ToString();
      playerRank.text = "Rank " + PlayerInfo.instance.currentRank.ToString();
      timeToWait = Random.Range(timeToWaitMin, timeToWaitMax);
      Invoke(nameof(MatchFound), timeToWait);
      foundText.rectTransform.position = new Vector3(foundText.rectTransform.position.x-offset, foundText.rectTransform.position.y, foundText.rectTransform.position.z);
      enemyProfil.rectTransform.position = new Vector3(enemyProfil.rectTransform.position.x, enemyProfil.rectTransform.position.y+offset, enemyProfil.rectTransform.position.z);
      ChosingMatch();
   }

   private void ChosingMatch()
   {
      chosen = possibilities[Random.Range(0, possibilities.Count)];
   }

   private void Update()
   {
      if (matchFound) return;
      loadingCircle.transform.eulerAngles = new Vector3(loadingCircle.transform.eulerAngles.x, loadingCircle.transform.eulerAngles.y, loadingCircle.transform.eulerAngles.z+ 1);
   }

   public void MatchFound()
   {
      matchFound = true;
      var list = chosen.possibleNames.Split(" ");
      chosen.currentName = list[Random.Range(0, ((ICollection)list).Count)];
      chosen.currentLogo = chosen.possiblesLogo[Random.Range(0, chosen.possiblesLogo.Count)];
      enemyName.text = chosen.currentName;
      PlayerInfo.instance.currentOpponent = chosen;
      enemyLevel.text = "Level " + chosen.level;
      enemyRank.text = "Rank " + chosen.rank;
      foundText.rectTransform.DOMove( new Vector3(foundText.rectTransform.position.x+offset, foundText.rectTransform.position.y, foundText.rectTransform.position.z), 1) ;
      enemyProfil.rectTransform.DOMove( new Vector3(enemyProfil.rectTransform.position.x, enemyProfil.rectTransform.position.y-offset, enemyProfil.rectTransform.position.z), 1) ;
      GetComponent<SceneLoader>().LoadScene(sceneName, 3f);
   }
}
