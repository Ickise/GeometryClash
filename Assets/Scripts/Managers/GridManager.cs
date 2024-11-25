using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public static GridManager gridManager;
    private Grid grid;
    private List<Tile> tiles;
    [SerializeField] private Tilemap playerTileMap;
    public Vector3Int currentTile;
    [SerializeField] public Vector2 previousMousePos ;
    [SerializeField] public GameObject highLight;
    [SerializeField] public Unit UnitPrefab;
    [SerializeField] public UnitScriptable testUnit;
    public CardUnit selected;
    private float cooldown;


    public Transform enemyTower;
    
    

    
    private void Awake()
    {
        if (gridManager != null)
            Destroy(this);
        else gridManager = this;
        grid = GetComponent<Grid>();
        highLight = Instantiate(highLight);
    }

    private void Start()
    {
        InitializeGrid();
    }

    [ContextMenu("GenerateGrid")]
    public void InitializeGrid()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
            }
        }
    }
    
    public void SetupBoard()
    {
        
    }
    
    Vector3Int GetMousePosition () {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(InputManager.manager.GetCurrentPos());
        currentTile = grid.WorldToCell(mouseWorldPos);
        return grid.WorldToCell(mouseWorldPos);
    }
    

    private void Update()
    {
        if(selected && playerTileMap.GetTile(GetMousePosition()))
            highLight.transform.position = new Vector3(GetMousePosition().x + 0.5f, GetMousePosition().y , 0);
        if (cooldown > 0)
            cooldown -= Time.deltaTime;
    }

    [ContextMenu("Testing Spawwn")]
    public void Testing()
    {
        Spawing(selected.data);
    }

    private void Spawing(UnitScriptable unit)
    {
        var current = Instantiate(UnitPrefab, highLight.transform.position, Quaternion.identity);
        current.gameObject.name = unit.name;
        current.data = unit;
        current.isPlayer = true;
        cooldown = 0.5f;
    }
}
