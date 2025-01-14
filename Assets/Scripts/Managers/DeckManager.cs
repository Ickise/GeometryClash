using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckManager : MonoBehaviour
{
    public List<UnitScriptable> units = new();
    private int maxCount = 5; 
    [SerializeField]private Transform layout; 
    [SerializeField]private CardShow prefabPanel; 
    private List<CardShow> panels = new ();
    [SerializeField] private Button confirmationButton;
    [SerializeField] private TMP_Text text;
    private CardShow selectedCard;
    
    [Header("Info UI")]
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private Image longInputImage ;
    [SerializeField] private Image infoImage;
    [SerializeField] private Image infoPanel;
    [SerializeField] private Image infoLogo;
    [SerializeField] private TMP_Text infoType;
    [SerializeField] private TMP_Text cardLevelText;
    [SerializeField] private TMP_Text cardLevelSliderText;
    [SerializeField] private Button levelUpBtn;
    [SerializeField] private Slider levelUpSlider;
    private Vector3 startPos;
    private Vector3 endPos;
    
    public static DeckManager Deck { get; private set; }
    private void Awake()
    {
        if(Deck == null) Deck = this;
        else Destroy(this);
        infoPanel.gameObject.SetActive(false);
        if(!PlayerInfo.instance) return;
        foreach (var unit in PlayerInfo.instance.deck)
            AddUnit(unit);
        UpdateImage(3);
        CheckCards();
    }

    public void Reset()
    {
        units.Clear();
        foreach (var elem in panels)
        {
            Destroy(elem);
        }
        CollectionLibrary.manager.CreateCards();
    }
    private void Start()
    {
        CheckCards();
        endPos = infoPanel.rectTransform.transform.position;
        startPos = endPos;
        startPos.y -= 1500;
        infoPanel.gameObject.SetActive(true);
        infoPanel.rectTransform.DOMove(startPos, 0);
    }

    public bool CanGo() => confirmationButton.interactable;
    private void CheckCards()
    {
        confirmationButton.interactable = units.Count >= maxCount || (PlayerInfo.instance.deck.Count >= maxCount &&  units.Count >= maxCount);
        text.text = $"You must have {maxCount} units in your deck to play !";
        text.gameObject.SetActive(!confirmationButton.interactable);
    }

    public bool IfSelected(UnitScriptable data)
    {
        return (units.Contains(data));
    }
    public void AddUnit(UnitScriptable unit)
    {
        if (units.Count >= maxCount || units.Contains(unit)) return;
        CollectionLibrary.manager.CreateCards();
        units.Add(unit);
        var currentPanel = Instantiate(prefabPanel, layout);
        currentPanel.data = unit;
        currentPanel.isSelected = true;
        panels.Add(currentPanel);
        CheckCards();
        UpdateImage(3);
    }
    public void RemoveUnit(UnitScriptable data)
    {
        UpdateImage(3);
        if(!units.Contains(data)) return;
        CollectionLibrary.manager.CreateCards();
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
        UpdateImage(3);
    }

    public void ShowCardInfo(CardShow card)
    {
        selectedCard = card;
        infoPanel.gameObject.SetActive(true);
        infoPanel.rectTransform.DOMove(startPos, 0);
        infoPanel.rectTransform.DOMove(endPos, 0.5f);
        infoImage.sprite = card.data.visual;
        infoPanel.color = card.data.rarity switch
        {
            rarity.normal => card.data.isUnlocked ? new  Color32(150, 150, 150,255) : new  Color32(100, 100, 100,255),
            rarity.rare => card.data.isUnlocked ? new  Color32(54, 230, 255,255) : new  Color32(116, 170, 173,255),
            rarity.epic => card.data.isUnlocked ? new  Color32(214, 96, 255,255) : new  Color32(165, 128, 175,255) ,
            rarity.legendary =>card.data.isUnlocked ? new  Color32(255, 189, 54,255): new  Color32(177, 158, 114,255) ,
            _ =>  infoPanel.color
        };
        infoLogo.sprite = card.data.visual;
        infoLogo.sprite = card.logo.sprite;
        infoLogo.color = infoPanel.color;
        var output = card.data.type.ToString().Substring(0, 1).ToUpper() + card.data.type.ToString().Substring(1).ToLower();
        infoType.text = output;
        
        if(card.data.currentLevel < 2) infoText.text = $"Name : {card.data.name} \n Cost :{card.data.cost}$  \n Life : {card.data.life} + \n Speed : {card.data.moveSpeed } \n Attack : {card.data.attack} \n Attack Range : {card.data.AttackArea} \n Attack Distance : {card.data.attackDistance} \n  Attack Speed : {card.data.attackSpeed  += card.data.attackSpeed * card.data.currentLevel/10 }\n Abilities : {card.data.ability + " " + card.data.note} ";
        else infoText.text = $"Name : {card.data.name} \n Cost :{card.data.cost}$  \n<color=#C7CFC8> Life : {card.data.life } = {card.data.life * card.data.currentLevel/10}</color> \n Speed : {card.data.moveSpeed } \n<color=#C7CFC8>Attack : {card.data.attack} + {card.data.attack * card.data.currentLevel/10} </color>\n Attack Range : {card.data.AttackArea} \n Attack Distance : {card.data.attackDistance} \n  Attack Speed : {card.data.attackSpeed  += card.data.attackSpeed * card.data.currentLevel/10 }\n Abilities : {card.data.ability + " " + card.data.note} ";
        var max = card.data.currentLevel == card.data.maxLevel;
        levelUpBtn.gameObject.SetActive(!max && card.data.number >= card.data.needForLevel);
        levelUpSlider.gameObject.SetActive(!max);
        cardLevelSliderText.gameObject.SetActive(!max);
        levelUpBtn.interactable = card.data.number >= card.data.needForLevel;
        levelUpBtn.GetComponentInChildren<TMP_Text>().text = $"Level Up for {(card.data.currentLevel + 1)* 1000}G";
        levelUpSlider.value = card.data.number >= card.data.needForLevel ? levelUpSlider.maxValue : (float)card.data.number / card.data.needForLevel;
        cardLevelSliderText.text = $"{card.data.number} / {card.data.needForLevel}";
        cardLevelText.text = card.data.currentLevel.ToString(); 
    }

    public void HideCardInfo()
    {
        selectedCard.showingInfo = false;
        infoPanel.rectTransform.DOMove(startPos, 0.5f);
        selectedCard = null;
    }
    
    public void LevelUp()
    {
        var data = selectedCard.data;
        if (PlayerInfo.instance.money < (data.currentLevel + 1) * 1000) return;
        PlayerInfo.instance.AddMoney(-(data.currentLevel + 1)* 1000);
        if (data.number < data.needForLevel || data.currentLevel >= data.maxLevel) return;
        data.currentLevel++;
        data.number -= data.needForLevel;
        data.needForLevel *= 2;
        CollectionLibrary.manager.CreateCards();
        ShowCardInfo(selectedCard);
    }

    public void UpdateImage(float value)
    {
        longInputImage.gameObject.transform.position = Inputs.manager.touch.screenPosition;
        longInputImage.fillAmount = value switch
        {
            >= 1 => 0,
            > 0.1f and < 1 => value,
            _ => 0
        };
    }
}
