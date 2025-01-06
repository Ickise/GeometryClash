using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckManager : MonoBehaviour
{
    private List<UnitScriptable> units = new();
    private int maxCount = 5; 
    [SerializeField]private Transform layout; 
    [SerializeField]private CardShow prefabPanel; 
    private List<CardShow> panels = new ();
    [SerializeField] private Button confirmationButton;
    [SerializeField] private TMP_Text text;
    private CardShow selectedCard;
    
    [Header("Info UI")]
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private Image infoImage;
    [SerializeField] private Image infoPanel;
    [SerializeField] private Image infoLogo;
    [SerializeField] private TMP_Text infoType;
    [SerializeField] private TMP_Text cardLevelText;
    [SerializeField] private TMP_Text cardLevelSliderText;
    [SerializeField] private Button levelUpBtn;
    [SerializeField] private Slider levelUpSlider;
    
    public static DeckManager Deck { get; private set; }
    private void Awake()
    {
        if(Deck == null) Deck = this;
        else Destroy(this);
        infoPanel.gameObject.SetActive(false);
        confirmationButton.interactable = false;
        text.text = $"You must have {maxCount} units in your deck to play !";
        text.gameObject.SetActive(true);
        if(!PlayerInfo.instance) return;
        foreach (var unit in PlayerInfo.instance.deck)
            AddUnit(unit);
    }
    public void AddUnit(UnitScriptable unit)
    {
        if (units.Count >= maxCount || units.Contains(unit)) return;
        units.Add(unit);
        var currentPanel = Instantiate(prefabPanel, layout);
        currentPanel.data = unit;
        currentPanel.isSelected = true;
        panels.Add(currentPanel);
        if (units.Count < maxCount) return;
        confirmationButton.interactable = true;
        text.gameObject.SetActive(false);
    }
    public void RemoveUnit(UnitScriptable data)
    {
        print("removing "  + data.name);
        if(!units.Contains(data)) return;
        var num = units.IndexOf(data);
        print(num);
        units.RemoveAt(num);
        Destroy(panels[num].gameObject);
        panels.RemoveAt(num);
        confirmationButton.interactable = false;
    }

    public void SetInfo()
    {
        if(!PlayerInfo.instance) return;
        PlayerInfo.instance.deck = units;
        for (var i = 0; i < units.Count; i++)
        {
            PlayerPrefs.SetString($"Card{i}", PlayerInfo.instance.deck[i].name);
        }
    }

    public void ShowCardInfo(CardShow card)
    {
        selectedCard = card;
        infoPanel.gameObject.SetActive(true);
        infoImage.sprite = card.data.visual;
        infoPanel.color = card.data.rarity switch
        {
            rarity.normal => new  Color32(150, 150, 150,255),
            rarity.rare => new  Color32(54, 230, 255,255),
            rarity.epic => new  Color32(214, 96, 255,255),
            rarity.legendary =>new  Color32(255, 189, 54,255),
            _ =>  infoPanel.color
        };
        infoLogo.sprite = card.data.visual;
        infoLogo.sprite = card.logo.sprite;
        infoLogo.color = infoPanel.color;
        var output = card.data.type.ToString().Substring(0, 1).ToUpper() + card.data.type.ToString().Substring(1).ToLower();
        infoType.text = output;
        infoText.text = $"Name : {card.data.name} \n Cost :{card.data.cost}$  \n Life : {card.data.life} \n Speed : {card.data.moveSpeed} \n Attack : {card.data.attack} \n Attack Range : {card.data.AttackArea} \n Attack Distance : {card.data.attackDistance} \n  Attack Speed : {card.data.attackSpeed}\n Abilities : {card.data.ability + " " + card.data.note} ";
        var max = card.data.currentLevel == card.data.maxLevel;
        levelUpBtn.gameObject.SetActive(!max);
        levelUpSlider.gameObject.SetActive(!max);
        cardLevelSliderText.gameObject.SetActive(!max);
        levelUpBtn.interactable = card.data.number >= card.data.needForLevel;
        levelUpBtn.GetComponentInChildren<TMP_Text>().text = "Level Up fro 500G";
        levelUpSlider.value = card.data.number >= card.data.needForLevel
            ? levelUpSlider.maxValue
            : (float)card.data.number / card.data.needForLevel;
        cardLevelSliderText.text = $"{card.data.number} / {card.data.needForLevel}";
        cardLevelText.text = card.data.currentLevel.ToString(); 
    }

    public void HideCardInfo()
    {
        selectedCard.showingInfo = false;
        selectedCard = null;
    }
    
    public void LevelUp()
    {
        var data = selectedCard.data;
        if (data.number < data.needForLevel || data.currentLevel >= data.maxLevel) return;
        data.currentLevel++;
        data.number -= data.needForLevel;
        data.needForLevel *= 2;
        CollectionLibrary.manager.CreateCards();
        ShowCardInfo(selectedCard);
    }
}
