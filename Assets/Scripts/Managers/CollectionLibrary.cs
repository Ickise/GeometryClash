using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class CollectionLibrary : MonoBehaviour
{
    [SerializeField]private List<UnitScriptable> allUnits = new();
    private List<CardShow> cards = new();
    [SerializeField] private CardShow cardShow;
    [SerializeField] private Transform layout;

    private void Awake()
    {
        CreateCards();
        if(!PlayerInfo.instance) return;
        PlayerInfo.instance.deck.Clear();
        for (var i = 0; i < 6; i++)
        {
            if(PlayerPrefs.HasKey($"Card{i}"))
            {
                print(allUnits.Find(x => x.name == PlayerPrefs.GetString($"Card{i}")).name);
                PlayerInfo.instance.deck.Add(allUnits.Find(x => x.name == PlayerPrefs.GetString($"Card{i}")));
            }
        }
    }
    

    private void DestroyCards()
    {
        foreach (var elem in cards)
        {
            Destroy(elem.gameObject);
        }

        cards.Clear();
    }

    private void CreateCards()
    {
        foreach (var elem in allUnits)
        {
            var current = Instantiate(cardShow, layout);
            current.data = elem;
            current.name = elem.name;
            cards.Add(current);
        }
    }
    
    /*
    [ContextMenu("Add in Inspector")]
    private void ListAllUnits()
    {
        allUnits.Clear();
        if (!AssetDatabase.IsValidFolder($"Assets/ScriptableObjects/Units")) return;
        var filePaths = Directory.GetFiles($"Assets/ScriptableObjects/Units");
        if (filePaths.Length <= 0) return;
        foreach (var t in filePaths)
        {
            var obj = AssetDatabase.LoadAssetAtPath(t, typeof(UnitScriptable));
            if (obj is not UnitScriptable asset) continue;
            if (!allUnits.Contains(asset)) allUnits.Add(asset);
        }
    }*/
    [ContextMenu("AddTest")]
    private void AddTest()
    {
        DeckManager.Deck.AddUnit(allUnits[Random.Range(0, allUnits.Count)]);
    }



    [ContextMenu("name")]
    public void SortByName()
    {
        ChangeOrderByData(TypeOfSort.name);
    }
    
    [ContextMenu("life")]
    public void SortByLife()
    {
        ChangeOrderByData(TypeOfSort.life);
    }
    
    [ContextMenu("rarity")]
    public void SortByRarity()
    {
        ChangeOrderByData(TypeOfSort.rarity);
    }


    private void ChangeOrderByData(TypeOfSort typeOfSort)
    {
        DestroyCards();
        switch (typeOfSort)
        {
            case TypeOfSort.name:
                allUnits.Sort((a, b) => a.name.CompareTo(b.name));
                break;
            case TypeOfSort.rarity:
                allUnits.Sort((a, b) => a.rarity.CompareTo(b.rarity));
                break;
            case TypeOfSort.life:
                allUnits.Sort((a, b) => a.life.CompareTo(b.life));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(typeOfSort), typeOfSort, null);
        }
        CreateCards();
    }
}

public enum TypeOfSort
{
    name,
    rarity,
    life,
}
