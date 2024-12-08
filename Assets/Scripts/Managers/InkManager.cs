using UnityEngine;

public class InkManager : MonoBehaviour
{
    public static InkManager instance;

    [SerializeField, Header("References")] private InkUI _inkUI;

    [SerializeField,Header("InkManager Settings"),
     Tooltip(
         "Cette variable permet de modifier le temps qu'il faut pour générer de l'encre et update le visuel du stock d'encre, 1 = 1sec")]
    private float interval = 1f;

    [SerializeField, Tooltip("Permet de modifier le nombre d'encre en stock en début de partie")]
    private int startingInkStock;

    private int playerInk = 0;

    private float time;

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
    }

    private void Update()
    {
        time += Time.deltaTime;
        OnInterval();
    }

    private void OnInterval() //cette fonction permet qu'à chaque interval l'intérieur de la fonction se joue
    {
        _inkUI.UpdateRadialImage(time);

        if (time >= interval)
        {
            IncreaseInk(1);
            _inkUI.UpdateInkNumber(playerInk);
            time -= interval;
        }
    }

    public void
        IncreaseInk(int increaseValue) //on pourra utiliser cette fonctions un peu partout pour ajouter de l'encre
    {
        playerInk += increaseValue;
    }

    public void
        DecreaseInk(int decreaseValue) //on pourra utiliser cette fonctions un peu partout pour enlever de l'encre
    {
        playerInk -= decreaseValue;
    }
}