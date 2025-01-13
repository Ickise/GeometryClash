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


   public static SceneLoader loader;
   private void Awake()
   {
      if (loader == null) loader = this;
   }

   private void Start()
   {
      loadingImage.gameObject.SetActive(true);
      loadingImage.DOFade(0, 1);
   }

   public void ForceLoadScene(string sceneName)
   {
      SceneManager.LoadScene(sceneName);
   }

   public void LoadScene(string sceneName)
   {
      Time.timeScale = 1;
      StartCoroutine(LoadingScene(sceneName));
   }
   public void LoadScene(string sceneName, float time)
   {
      Time.timeScale = 1;
      StartCoroutine(LoadingScene(sceneName, time));
   }
   
   //Coroutine afin de mettre une animation de changement de scène
   private IEnumerator LoadingScene(string sceneName, float time = 0)
   {
      yield return new WaitForSeconds(time);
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

   public void Transition()
   {
      loadingImage.DOFade(1, 0.5f);
      Invoke(nameof(Transition2), 1);
   }

   private void Transition2()
   {
      loadingImage.DOFade(0, 0.5f);
   }
}
