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
    [SerializeField] private GameObject lockImage;
    private Image bacgroundColor;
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
