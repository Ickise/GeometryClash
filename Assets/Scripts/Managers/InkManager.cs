using System;
using UnityEngine;

public class InkManager : MonoBehaviour
{
    public static InkManager instance;

    public int playerInk { get; private set; }
    
    [HideInInspector] public int enemyInk = 10;

    [SerializeField, Header("References")] private InkUI _inkUI;

    [SerializeField, Header("Settings"),
     Tooltip(
         "Cette variable permet de modifier le temps qu'il faut pour générer de l'encre et update le visuel du stock d'encre, 1 = 1sec")]
    private float interval = 2f;

    [SerializeField] private int playerInkProduction = 1;
    [SerializeField] private int enemyInkProduction = 1;

    [SerializeField, Tooltip("Permet de modifier le nombre d'encre en stock en début de partie")]
    private int startingInkStock = 15;

    private float time;
    
    private void Awake()
    {
        PreInitialize();
    }

    public bool CheckPlayerInk(int cost)
    {
        var price = cost <= playerInk;
        if (!price) GridManager.gridManager.ResetPos();
        return price;
    }

    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        playerInk = startingInkStock;
        enemyInk = startingInkStock;
    }

    private void Start()
    {
        _inkUI.UpdateInkNumber(playerInk);
    }

    private void Update()
    {
        time += Time.deltaTime;
        OnInterval();
    }

    private void OnInterval()
    {
        _inkUI.UpdateRadialImage(time, interval);

        if (time >= interval)
        {
            IncreaseInk(playerInkProduction, true);
            IncreaseInk(enemyInkProduction, false);
            _inkUI.UpdateInkNumber(playerInk);
            time -= interval;
        }
    }

    public void IncreaseInk(int increaseValue, bool isPlayer)
    {
        if (isPlayer)
        {
            playerInk += increaseValue;
        }
        else
        {
            enemyInk += increaseValue;
        }
    }

    public void DecreaseInk(int decreaseValue, bool isPlayer)
    {
        if (isPlayer)
        {
            if (playerInk < decreaseValue) playerInk = 0;
            else playerInk -= decreaseValue;
        }
        else
        {
            if (enemyInk < decreaseValue) enemyInk = 0;
            else enemyInk -= decreaseValue;
        }
    }

    public void IncreaseInkProduction(int increaseValue, bool isPlayer)
    {
        if (isPlayer)
        {
            print(increaseValue);
            playerInkProduction += increaseValue;
        }
        else
        {
            enemyInkProduction += increaseValue;
        }
    }

    public void DecreaseInkProduction(int decreaseValue, bool isPlayer)
    {
        if (isPlayer)
        {
            playerInkProduction -= decreaseValue;
        }
        else
        {
            enemyInkProduction -= decreaseValue;
        }
    }
}