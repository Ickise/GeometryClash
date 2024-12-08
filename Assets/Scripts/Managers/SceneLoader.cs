using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
   [SerializeField] private Image loadingImage;

   private void Start()
   {
      loadingImage.gameObject.SetActive(true);
      loadingImage.DOFade(0, 1);
   }

   public void LoadScene(string sceneName)
   {
      StartCoroutine(LoadingScene(sceneName));
   }
   
   //Coroutine afin de mettre une animation de changement de scène
   private IEnumerator LoadingScene(string sceneName)
   {
      loadingImage.DOFade(1, 0.5f);
      yield return new WaitForSeconds(0.5f);
      SceneManager.LoadScene(sceneName);
   }


   public void QuitGame()
   {
      StartCoroutine(QuittingGame());
   }
   private IEnumerator QuittingGame()
   {
      loadingImage.DOFade(1, 0.5f);
      yield return new WaitForSeconds(0.5f);
      Application.Quit();
   }
}
