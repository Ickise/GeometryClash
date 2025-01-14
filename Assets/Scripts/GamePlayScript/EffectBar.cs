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
   

   private void Update()
   {
      sRender.color =GridManager.gridManager.PlayerHaveMore(col) ? Color.blue : Color.red; 
   }
}
