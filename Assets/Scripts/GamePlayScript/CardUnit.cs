using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class CardUnit : MonoBehaviour
{
   [SerializeField] private TMP_Text unitName;
   [SerializeField] private TMP_Text cost;
   public UnitScriptable data;
   private Image backgroundImg;
   [SerializeField] private Image unitImg;
   private GridManager gridManager;

   private void Start()
   {
      gridManager = GridManager.gridManager;
      backgroundImg = GetComponent<Image>();
      unitName = GetComponentInChildren<TMP_Text>();
      Unselection();
   }


   public void SetInfo(UnitScriptable unitData)
   {
      data = unitData;
      name = $"{unitData.name}Card";
      unitName.text = $"{unitData.name}";
      cost.text = $"{unitData.cost}";
      if(data.visual) unitImg.sprite = data.visual;
   }
   
   public void Selection()
   {
      if (!gridManager) return;
      backgroundImg.color = Color.white;
      if (gridManager.selected != null && gridManager.selected == this) return;
      gridManager.selected = this;
   }

   public void Change(bool setTrue)
   {
      gridManager.ChangeDrag(setTrue);
   }
   

   public void Unselection()
   {
      if(!data) return;
      backgroundImg.color = data.rarity switch
      {
         rarity.normal => new  Color32(150, 150, 150,255),
         rarity.rare => new  Color32(54, 230, 255,255),
         rarity.epic => new  Color32(214, 96, 255,255),
         rarity.legendary =>new  Color32(255, 189, 54,255),
         _ => backgroundImg.color
      };
   }
   
   
   
}
