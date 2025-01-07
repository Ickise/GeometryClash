using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class CollectionLibrary : MonoBehaviour
{
    [SerializeField]internal List<UnitScriptable> allUnits = new();
    private List<CardShow> cards = new();
    [SerializeField] private CardShow cardShow;
    [SerializeField] private Transform layout;
    
    [Header("Type Image")]
    [SerializeField] private List<TypeImage> typeImage ;

    public static CollectionLibrary manager;
    
    private void Awake()
    {
        if (manager == null) manager = this;
    }

    private void Start()
    {
        if(!PlayerInfo.instance) return;
        PlayerInfo.instance.deck.Clear();
        CreateCards();
        SortByRarity();
        for (var i = 0; i < 6; i++)
        {
            if(PlayerPrefs.HasKey($"Card{i}")) PlayerInfo.instance.deck.Add(allUnits.Find(x => x.name == PlayerPrefs.GetString($"Card{i}")));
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

    public void CreateCards()
    {
        DestroyCards();
        foreach (var elem in allUnits)
        {
            var current = Instantiate(cardShow, layout);
            if (elem.alwaysUnlocked) elem.isUnlocked = true;
            current.data = elem;
            current.name = elem.name;
            current.logo.sprite = typeImage.Find((x) => x.type == elem.type).sprite;
            current.outlineImage.SetActive(DeckManager.Deck && DeckManager.Deck.IfSelected(elem));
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
        Unlock(cards[cards.Count-2].data);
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
    public void SortByAttack()
    {
        ChangeOrderByData(TypeOfSort.attack);
    }
    public void SortByType()
    {
        ChangeOrderByData(TypeOfSort.type);
    }


    private void ChangeOrderByData(TypeOfSort typeOfSort)
    {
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
            case TypeOfSort.type:
                allUnits.Sort((a, b) => a.type.CompareTo(b.type));
                break;
            case TypeOfSort.attack:
                allUnits.Sort((a, b) => a.attack.CompareTo(b.attack));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(typeOfSort), typeOfSort, null);
        }
        CreateCards();
    }

    public void Unlock(UnitScriptable data)
    {
        data.isUnlocked = true;
        CreateCards();
    }
}

public enum TypeOfSort
{
    name,
    rarity,
    life,
    type,
    attack,
}

[Serializable]
struct TypeImage
{
    public Sprite sprite;
    public Type type;
}
