using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EffectBar : MonoBehaviour
{
   private Unit target;
   private bool isPlayer;
   private bool isActioned;
   [SerializeField]private Column col;
   private SpriteRenderer sRender;

   private void Start()
   {
      sRender = GetComponent<SpriteRenderer>();
   }

   private void OnTriggerEnter2D(Collider2D other)
   {
      if (!other.GetComponent<Unit>() || other.GetComponent<Unit>().col != col) return;
      isActioned = true;
      isPlayer = other.GetComponent<Unit>().isPlayer;
   }

   private void Update()
   {
      sRender.color =!isActioned ? Color.gray : isPlayer ? Color.blue : Color.red;
   }
}
