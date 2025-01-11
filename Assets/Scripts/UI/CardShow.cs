using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class CardShow : MonoBehaviour
{
    public UnitScriptable data;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text level;
    [SerializeField] private TMP_Text cost;
    [SerializeField] private Image sprite;
    [SerializeField] private Image notif;
    [SerializeField] private GameObject lockImage;
    public GameObject outlineImage;
    public Image logo;
    private Image bacgroundColor;
    public bool isSelected;
    float pressTime;
    private bool timerGO;
    public bool inChest;
    [HideInInspector]public bool showingInfo;
    void Start()
    {
        SetInfo();
    }

    public void SetInfo()
    {
        if (!data) return;
        lockImage.SetActive(!data.isUnlocked && !inChest);
        bacgroundColor = GetComponent<Image>();
        title.text = $"{data.name}";
        level.text = data.currentLevel.ToString();
        notif.color = data.number>= data.needForLevel && data.currentLevel < data.maxLevel ? Color.red : Color.clear;
        outlineImage.SetActive(false);
        cost.text = data.cost.ToString();
        if(data.visual) sprite.sprite = data.visual;
        bacgroundColor.color = data.rarity switch
        {
            rarity.normal => new  Color32(150, 150, 150,255),
            rarity.rare => new  Color32(54, 230, 255,255),
            rarity.epic => new  Color32(214, 96, 255,255),
            rarity.legendary =>new  Color32(255, 189, 54,255),
            _ => bacgroundColor.color
        };
        logo.color = bacgroundColor.color;
        GetComponent<Button>().interactable = data.isUnlocked || inChest;
    }

    public void Select()
    {
        timerGO = false;
        if(showingInfo || inChest) return;
        if(!DeckManager.Deck || !data.isUnlocked)return;
        if (!isSelected) DeckManager.Deck.AddUnit(data);
        else DeckManager.Deck.RemoveUnit(data);
    }

    public void Show()
    {
        timerGO = true;
    }
    
    private void Update()
    {
        if(timerGO)
        {
            pressTime += Time.deltaTime;
            DeckManager.Deck.UpdateImage(pressTime);
            if (!(pressTime > 1)) return;
            DeckManager.Deck.ShowCardInfo(this);
            showingInfo = true;
        }
        else
        {
            pressTime = 0;
        }
    }
    
}
