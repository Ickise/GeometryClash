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

   private bool dead;
   //[SerializeField] private InputAction action;


   private void Start()
   {
      currentLife = maxLife;
      TakeDamage(0);
      timer = coolDown;
   }


   public Vector3 pos() => transform.position;

   public void TakeDamage(float damage)
   {
      currentLife -= damage;
      lifeSlider.value = currentLife/maxLife ;
      if(currentLife <= 0)
      {
         GameManager.manager.CheckTowers();
         if(!dead) Handheld.Vibrate();
         dead = true;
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
