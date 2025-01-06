using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewCardShow : MonoBehaviour
{
    [SerializeField]private CardShow card;
    [SerializeField]private TMP_Text text;
    [SerializeField]private TMP_Text newItem;
    [SerializeField]private TMP_Text outOf;
    public List<UnitScriptable> datas;
    public List<int> number;
    private int index;
    void Start()
    {
        card.inChest = true;
        
    }


    public void Set()
    {
        index = 0;
        Next();
    }

    public void Next()
    {
        if(index >= datas.Count)
        {
            gameObject.SetActive(false);
            return;
        }
        outOf.text = $"{index + 1} / {number.Count}";
        card.data = datas[index];
        text.text = $"X {number[index]}";
        newItem.gameObject.SetActive(!datas[index].isUnlocked);
        if (!datas[index].isUnlocked) datas[index].isUnlocked = true;
        datas[index].number += number[index];
        card.SetInfo();
        CollectionLibrary.manager.CreateCards();
        index++;
    }
    
}
