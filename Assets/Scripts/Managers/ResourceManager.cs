using System;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager instance;

    [SerializeField, Header("Settings")] public int playerMoney; //sauvegarder cette donnée
    public int playerLeaguePoint; //sauvegarder cette donnée

    [SerializeField, Header("References")] private Reward victoryReward;
    [SerializeField] private Reward defeatReward;

    [Serializable]
    public struct Reward
    {
        public int Money { get; set; }
        public int LeaguePoint { get; set; }
        public GameObject Pack { get; set; } //remplacer par pack

        public Reward(int money, int leaguePoint, GameObject pack)
        {
            Money = money;
            LeaguePoint = leaguePoint;
            Pack = pack;
        }
    }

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
    }

    public void AddMoney(int moneyToAdd)
    {
        playerMoney += moneyToAdd;
        if(UIManager.manager) UIManager.manager.UpdateMoney();
    }

    public void AddLeaguePoint(int leaguePointToAdd)
    {
        playerLeaguePoint += leaguePointToAdd;
    }

    public Reward GetReward(bool win = false)
    {
        return win ? victoryReward : defeatReward;
    }

    public void AddReward()
    {
        AddMoney(GetReward().Money);
        AddLeaguePoint(GetReward().LeaguePoint);
    }
}