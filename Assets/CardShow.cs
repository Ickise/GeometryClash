using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardShow : MonoBehaviour
{
    public UnitScriptable data;
    [SerializeField] private TMP_Text title;
    [SerializeField] private Image sprite;
    private Image bacgroundColor;
    void Start()
    {
        bacgroundColor = GetComponent<Image>();
        bacgroundColor.color = Color.blue;
        title.text = data.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
