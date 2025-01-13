using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class OpenChestPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image background;
    [SerializeField] private Image logo;
    [SerializeField] private Button btn;
    [SerializeField] private Transform layout;
    private bool opening;
    [SerializeField] private ItemChest itemPrefab;
    [SerializeField] public rarity level = rarity.normal;
    [SerializeField] public NewCardShow show;
    private List<ItemChest> cards = new List<ItemChest>();
    void Start()
    {
        panel.SetActive(PlayerInfo.instance.newRank || PlayerInfo.instance.newLevel);
    }

    public void Set(Sprite ChestImg = null)
    {
        btn.gameObject.SetActive(false);
        logo.GetComponent<Button>().interactable = true;
        layout.gameObject.SetActive(false);
        show.gameObject.SetActive(false);
        if(ChestImg)logo.sprite = ChestImg;
        logo.color = Color.black;
        background.transform.DOScale(1, 0);
    }
    public void Open()
    {
        opening = true;
        logo.GetComponent<Button>().interactable = false;
        StartCoroutine(nameof(Opening));
    }

    void Update()
    {
       if(opening) background.transform.eulerAngles = new Vector3(background.transform.eulerAngles.x, background.transform.eulerAngles.y, background.transform.eulerAngles.z+ 0.5f);
    }

    private IEnumerator Opening()
    {
        var color = level switch
        {
            rarity.normal => new  Color32(150, 150, 150,255),
            rarity.rare => new  Color32(54, 230, 255,255),
            rarity.epic => new  Color32(214, 96, 255,255),
            rarity.legendary =>new  Color32(255, 189, 54,255),
            _ => throw new ArgumentOutOfRangeException()
        };
        logo.DOColor(color, 3);
        yield return new WaitForSeconds(2);
        background.transform.DOScale(0, 1);
        yield return new WaitForSeconds(1.25f);
        opening = false;
        panel.SetActive(true);
        ItemSelection();
        layout.gameObject.SetActive(true);
        show.gameObject.SetActive(true);
        show.Set();
        btn.gameObject.SetActive(true);
    }

    public void QuitChest()
    {
        SceneLoader.loader.Transition();
        Invoke(nameof(ChangePanel), 0.75f);
    }

    private void ChangePanel()
    {
        Set(logo.sprite);
        layout.gameObject.SetActive(false);
        foreach (var c in cards) Destroy(c.gameObject);
        cards.Clear();
        panel.SetActive(false);
    }

    private void ItemSelection()
    {
        var units =new List<UnitScriptable>();
        var num =new List<int>();
        var max = level switch
        {
            rarity.normal => 1,
            rarity.rare => 2,
            rarity.epic => 3,
            rarity.legendary => 6,
            _ => 0
        };
        var element = Random.Range(1, max);
        for (var i = 0; i <= element; i++)
        {
            var copies = Random.Range(1, 3);
            var current = Instantiate(itemPrefab, layout);
            current.number = copies;
            num.Add(copies);
            current.data = ChooseCard();
            units.Add(current.data);
            cards.Add(current);
        }
        show.datas = units;
        show.number = num;
    }


    private UnitScriptable ChooseCard()
    {
        var percent = Random.Range(0, 100);
        return CollectionLibrary.manager.allUnits[Random.Range(0, CollectionLibrary.manager.allUnits.Count)];
    }
}
