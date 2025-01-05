using System.Collections.Generic;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    public List<Unit> units;

    public int money;
    public int personalLeaguePoint;

    public string playerName;

    protected abstract void Initialize();
    protected abstract void PlaceUnit(Unit unit, Vector2Int position);
    

    protected void SetName(string name)
    {
        playerName = name;
    }

    protected void SetLeaguePoints(int leaguePoint)
    {
        personalLeaguePoint = leaguePoint;
    }
}