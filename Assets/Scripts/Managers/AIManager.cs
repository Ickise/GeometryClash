using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AIManager : MonoBehaviour
{
    [SerializeField, Header("References")] 
    private AIProfileData data;
    private List<UnitScriptable> aiDeck;
    [SerializeField] private Unit unitPrefab;
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap enemyTileMap;

    [SerializeField, Header("Settings")] 
    private float decisionInterval = 2f; 
    private float chanceOfSpawning = 0.75f; 
    private float decisionTimer;
    private GridManager gridManager;
    private InkManager inkManager;

    private Vector3Int currentTile;
    

    private void Start()
    {
        gridManager = GridManager.gridManager;
        inkManager = InkManager.instance;
    }

    private void Update()
    {
        if (decisionTimer < decisionInterval) decisionTimer += Time.deltaTime;
        else TryToPlaceUnit();
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void TryToPlaceUnit()
    {
        decisionTimer = 0;
        foreach (var unit in aiDeck.Where(unit => inkManager.enemyInk >= unit.cost).Where(unit => Random.value < chanceOfSpawning))
        {
            PlaceUnit(unit);
            break;
        }
    }
    private void PlaceUnit(UnitScriptable unit)
    {
        if (inkManager.enemyInk < unit.cost) return;
        var spawnCell =  new Vector3(GetRandomSpawnPosition().x - 0.5f, GetRandomSpawnPosition().y, GetRandomSpawnPosition().z);

        if (enemyTileMap.HasTile(GetRandomSpawnPosition())) return;
        var newUnit = Instantiate(unitPrefab, spawnCell, Quaternion.identity);
        newUnit.data = unit;
        newUnit.isPlayer = false;
        newUnit.canGo = true;
        gridManager.ApplyEffectOnUnit(newUnit, GetRandomSpawnPosition());
        inkManager.DecreaseEnemyInk(unit.cost);
    }

    private Vector3Int GetRandomSpawnPosition()
    {
        var x = Random.Range(0, 5);
        var y = Random.Range(6, 8);
        currentTile = grid.WorldToCell( new Vector3Int(x, y, 0));
        return currentTile; 
    }
}
