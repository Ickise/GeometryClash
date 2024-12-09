using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class CardUnit : MonoBehaviour
{
   private TMP_Text unitName;
   public UnitScriptable data;
   private Image backgroundImg;
   [SerializeField] private Image unitImg;
   private GridManager gridManager;

   private void Awake()
   {
      backgroundImg = GetComponent<Image>();
      unitName = GetComponentInChildren<TMP_Text>();
      Unselection();
      gridManager = GridManager.gridManager;
   }


   public void SetInfo(UnitScriptable unitData)
   {
      data = unitData;
      name = $"{unitData.name}Card";
      unitName.text = $"{unitData.name}\n Cost : {unitData.cost}";
   }
   
   public void Selection()
   {
      backgroundImg.color = Color.blue;
      if (gridManager.selected == this) return;
      if(gridManager.selected ) GridManager.gridManager.selected.Unselection();
      gridManager.selected = this;
   }
   

   public void Unselection()
   {
      backgroundImg.color = Color.black;
   }
   
   
   
}
