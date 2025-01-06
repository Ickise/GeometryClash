using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemChest : MonoBehaviour
{
    [SerializeField]private CardShow card;
    [SerializeField]private TMP_Text numberText;
    public int number;
    public UnitScriptable data;

    private void Start()
    {
        card.data = data;
        card.inChest = true;
        numberText.text = $"X {number}";
    }
}
