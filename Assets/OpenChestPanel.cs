using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class OpenChestPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image background;
    [SerializeField] private Image logo;
    [SerializeField] private Button btn;
    private bool opening;
    void Start()
    {
        panel.SetActive(false);
        Set();
    }

    public void Set()
    {
        btn.gameObject.SetActive(false);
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
        opening = false;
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
        panel.SetActive(false);
    }
}
