using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AIManager : MonoBehaviour
{
    [SerializeField, Header("References")] 
    private List<UnitScriptable> aiDeck;
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap enemyTileMap;

    [SerializeField, Header("Settings")] 
    private float decisionInterval = 2f; 

    private Vector3Int currentTile;

    private void Start()
    {
        StartCoroutine(AIDecisionLoop());
    }

    private IEnumerator AIDecisionLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(decisionInterval);
            TryToPlaceUnit();
        }
    }

    private void TryToPlaceUnit()
    {
        foreach (UnitScriptable unit in aiDeck)
        {
            if (InkManager.instance.enemyInk >= unit.cost)
            {
                if (Random.value < 0.75f) 
                {
                    PlaceUnit(unit);
                    break; 
                }
            }
        }
    }

    private void PlaceUnit(UnitScriptable unit)
    {
        Vector3 spawnCell =  new Vector3(GetRandomSpawnPosition().x + 0.5f, GetRandomSpawnPosition().y, GetRandomSpawnPosition().z);

        if (!enemyTileMap.HasTile(GetRandomSpawnPosition()))
        {
            var newUnit = Instantiate(unitPrefab, spawnCell, Quaternion.identity);
            newUnit.data = unit;
            newUnit.isPlayer = false;

            GridManager.gridManager.ApplyEffectOnUnit(newUnit, GetRandomSpawnPosition());

            InkManager.instance.DecreaseEnemyInk(unit.cost);
        }
    }

    private Vector3Int GetRandomSpawnPosition()
    {
        int x = Random.Range(0, 5);
        int y = Random.Range(6, 8);
        currentTile = grid.WorldToCell( new Vector3Int(x, y, 0));
        return currentTile; 
    }
}
