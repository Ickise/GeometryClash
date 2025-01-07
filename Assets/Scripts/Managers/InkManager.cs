using UnityEngine;

public class InkManager : MonoBehaviour
{
    public static InkManager instance;

    [SerializeField, Header("References")] private InkUI _inkUI;

    [SerializeField, Header("Settings"),
     Tooltip(
         "Cette variable permet de modifier le temps qu'il faut pour générer de l'encre et update le visuel du stock d'encre, 1 = 1sec")]
    private float interval = 1f;

    [SerializeField, Tooltip("Permet de modifier le nombre d'encre en stock en début de partie")]
    private int startingInkStock;

    private int playerInk = 0;

    private float time;

    public int enemyInk = 0;

    private void Awake()
    {
        PreInitialize();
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

    private void Update()
    {
        time += Time.deltaTime;
        OnInterval();
    }

    //cette fonction permet qu'à chaque interval l'intérieur de la fonction se joue
    private void OnInterval()
    {
        _inkUI.UpdateRadialImage(time);

        if (time >= interval)
        {
            IncreaseInk(1, true);
            IncreaseInk(1, false);
            _inkUI.UpdateInkNumber(playerInk);
            time -= interval;
        }
    }

    //on pourra utiliser cette fonction un peu partout pour ajouter de l'encre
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

    //on pourra utiliser cette fonction un peu partout pour enlever de l'encre
    public void DecreaseInk(int decreaseValue, bool isPlayer)
    {
        if (isPlayer)
        {
            if (playerInk < decreaseValue) return;
            playerInk -= decreaseValue;
        }
        else
        {
            if (enemyInk < decreaseValue) return;
            enemyInk -= decreaseValue;
        }
    }

    //je refacto plus tard pour gagner du temps pour le proto
    public void DecreaseEnemyInk(int decreaseValue)
    {
        if (enemyInk < decreaseValue) return;
        enemyInk -= decreaseValue;
    }
}