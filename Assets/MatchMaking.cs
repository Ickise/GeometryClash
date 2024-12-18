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
   [SerializeField] private Image loadingCircle;
   private float timeToWait;
   private bool matchFound;
   [SerializeField] private float timeToWaitMin;
   [SerializeField] private float timeToWaitMax;
   [SerializeField] private Image foundText;
   [SerializeField] private Button btn;
   [SerializeField] private float offset = 1000;


   private void Start()
   {
      timeToWait = Random.Range(timeToWaitMin, timeToWaitMax);
      Invoke(nameof(MatchFound), timeToWait);
      foundText.rectTransform.position = new Vector3(foundText.rectTransform.position.x-offset, foundText.rectTransform.position.y, foundText.rectTransform.position.z);
   }

   private void Update()
   {
      if (matchFound) return;
      loadingCircle.transform.eulerAngles = new Vector3(loadingCircle.transform.eulerAngles.x, loadingCircle.transform.eulerAngles.y, loadingCircle.transform.eulerAngles.z+ 1);
   }

   public void MatchFound()
   {
      matchFound = true;
      foundText.rectTransform.DOMove( new Vector3(foundText.rectTransform.position.x+offset, foundText.rectTransform.position.y, foundText.rectTransform.position.z), 1) ;
      GetComponent<SceneLoader>().LoadScene("proto", 1.5f);
   }
}
