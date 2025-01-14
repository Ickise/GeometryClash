using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class Tower : MonoBehaviour, IDamageable
{
   [SerializeField] int maxLife = 100;
   public float currentLife;
   [SerializeField] private Slider lifeSlider;
   [SerializeField] private float coolDown = 2;
   [SerializeField] private float timer = 2;
   [SerializeField] public bool isPlayer = false;
   public Column col;

   public bool dead;
   //[SerializeField] private InputAction action;


   private void Start()
   {
      currentLife = maxLife;
      TakeDamage(0);
      timer = coolDown;
   }


   public Vector3 pos() => transform.position;
   public bool CheckPlayer(bool currentPlayer)
   {
      return currentPlayer == isPlayer;
   }

   public bool CheckLine(Column currentCol)
   {
      return currentCol == col;
   }


   public void TakeDamage(float damage, Vector2 area = new Vector2())
   {
      currentLife -= damage;
      if (currentLife > maxLife) currentLife = maxLife;
      lifeSlider.value = currentLife/maxLife ;
      if(currentLife <= 0)
      {
         if(!dead)
         {
            //Handheld.Vibrate();
            Camera.main.DOShakePosition(0.25f, 1.5f, 15, 200,true, ShakeRandomnessMode.Full);
            dead = true;
         }
         GameManager.manager.CheckTowers();
      }
   }

   private void Update()
   {
   }

   /*
   private void OnCollisionStay2D (Collision2D other)
   {
      if (timer <= 0) timer = coolDown;
      if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
      other.gameObject.GetComponent<IDamageable>().TakeDamage(0.5f);
   }
   */
   
}
