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
    public static DeckManager Deck { get; private set; }
    private void Awake()
    {
        if(Deck == null) Deck = this;
        else Destroy(this);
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
    }
}
