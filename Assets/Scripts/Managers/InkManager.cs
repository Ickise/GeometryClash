using UnityEngine;

public class InkManager : MonoBehaviour
{
    public static InkManager instance;
    
    [SerializeField] private InkUI _inkUI;

    [SerializeField] private float interval = 1f;

    [SerializeField] private int startingInkStock;
    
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

    private void OnInterval()
    {
        _inkUI.UpdateRadialImage(time);

        if (time >= interval)
        {
            IncreaseInk(1);
            _inkUI.UpdateInkNumber(playerInk);
            time -= interval;
        }
    }

    public void IncreaseInk(int increaseValue)
    {
        playerInk += increaseValue;
    }
    
    public void DecreaseInk(int decreaseValue)
    {
        playerInk -= decreaseValue;
    }
}