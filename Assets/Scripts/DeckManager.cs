using System;
using System.Collections;
using System.Collections.Generic;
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
    public static DeckManager Deck { get; private set; }
    private void Awake()
    {
        if(Deck == null) Deck = this;
        else Destroy(this);
        confirmationButton.interactable = false;
    }
    public void AddUnit(UnitScriptable unit)
    {
        if (units.Count >= maxCount || units.Contains(unit)) return;
        units.Add(unit);
        var currentPanel = Instantiate(prefabPanel, layout);
        currentPanel.data = unit;
        panels.Add(currentPanel);
        if(units.Count >= maxCount) confirmationButton.interactable = true;
    }
    public void RemoveUnit(int num)
    {
        if (units.Count < num) return;
        units.RemoveAt(num);
        panels.RemoveAt(num);
    }
}
