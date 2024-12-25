using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CardShow : MonoBehaviour
{
    public UnitScriptable data;
    [SerializeField] private TMP_Text title;
    [SerializeField] private Image sprite;
    [SerializeField] private GameObject lockImage;
    private Image bacgroundColor;
    public bool isSelected;
    void Start()
    {
        lockImage.SetActive(!data.isUnlocked);
        bacgroundColor = GetComponent<Image>();
        title.text = $"{data.name}\n Cost : {data.cost}";
        if(data.visual) sprite.sprite = data.visual;
        bacgroundColor.color = data.rarity switch
        {
            rarity.normal => new  Color32(150, 150, 150,255),
            rarity.rare => new  Color32(54, 230, 255,255),
            rarity.epic => new  Color32(214, 96, 255,255),
            rarity.legendary =>new  Color32(255, 189, 54,255),
            _ => bacgroundColor.color
        };
        GetComponent<Button>().interactable = data.isUnlocked;
    }
    public void Select()
    {
        if(!DeckManager.Deck || !data.isUnlocked)return;
        if (!isSelected) DeckManager.Deck.AddUnit(data);
        else DeckManager.Deck.RemoveUnit(data);
        var color = bacgroundColor.color;
        color.a = isSelected ? 0.25f : 1f;
        bacgroundColor.color = color;
    }
}
