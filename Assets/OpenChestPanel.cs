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
        panel.SetActive(false);
        Set();
    }

    public void Set()
    {
        btn.gameObject.SetActive(false);
        layout.gameObject.SetActive(false);
        show.gameObject.SetActive(false);
        logo.color = Color.black;
        background.transform.DOScale(1, 0);
    }
    public void Open()
    {
        opening = true;
        StartCoroutine("Opening");
    }

    void Update()
    {
       if(opening) background.transform.eulerAngles = new Vector3(background.transform.eulerAngles.x, background.transform.eulerAngles.y, background.transform.eulerAngles.z+ 0.5f);
    }

    private IEnumerator Opening()
    {
        logo.DOColor(Color.white, 3);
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
        Invoke(nameof(ChagePanel), 0.75f);
    }

    void ChagePanel()
    {
        Set();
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
            rarity.normal => 2,
            rarity.rare => 4,
            rarity.epic => 6,
            rarity.legendary => 10,
            _ => 0
        };
        var element = Random.Range(1, max);
        for (var i = 0; i <= element; i++)
        {
            var copies = Random.Range(1, 3);
            var current = Instantiate(itemPrefab, layout);
            current.number = copies;
            num.Add(copies);
            current.data = CollectionLibrary.manager.allUnits[Random.Range(0, CollectionLibrary.manager.allUnits.Count)];
            units.Add(current.data);
            cards.Add(current);
        }
        show.datas = units;
        show.number = num;
    }
}
