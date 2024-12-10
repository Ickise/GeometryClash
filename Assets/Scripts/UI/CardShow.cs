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
        title.text = data.name;
        bacgroundColor.color = data.rarity switch
        {
            rarity.normal => Color.gray,
            rarity.rare => Color.cyan,
            rarity.epic => Color.magenta,
            rarity.legendary => Color.yellow,
            _ => bacgroundColor.color
        };
        GetComponent<Button>().interactable = data.isUnlocked;
    }
    public void Select()
    {
        if(!DeckManager.Deck || !data.isUnlocked)return;
        if (!isSelected) DeckManager.Deck.AddUnit(data);
        else DeckManager.Deck.RemoveUnit(data);
    }
}
