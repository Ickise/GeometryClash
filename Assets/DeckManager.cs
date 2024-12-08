using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    private List<UnitScriptable> units = new();
    private int maxCount = 5; 
    [SerializeField]private Transform layout; 
    [SerializeField]private GameObject prefabPanel; 
    private List<GameObject> panels = new ();

    public static DeckManager Deck { get; private set; }
    private void Awake()
    {
        if(Deck == null) Deck = this;
        else Destroy(this);
    }

    public void AddUnit(UnitScriptable unit)
    {
        if (units.Count >= maxCount) return;
        units.Add(unit);
        var currentPanel = Instantiate(prefabPanel, layout);
        panels.Add(currentPanel);
    }

    public void RemoveUnit(int num)
    {
        if (units.Count < num) return;
        units.RemoveAt(num);
    }
}
