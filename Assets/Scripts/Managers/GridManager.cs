using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class GridManager : MonoBehaviour
{
    public static GridManager gridManager;
    private Grid grid;
    private List<Tile> tiles;
    public List<Unit> left = new();
    public List<Unit> middle = new();
    public List<Unit> right = new();
    [SerializeField] private Tilemap playerTileMap;
    public Vector3Int currentTile;
    [SerializeField] public Vector2 previousMousePos;
    [SerializeField] public GameObject highLight;
    [SerializeField] public Unit UnitPrefab;
    [SerializeField] public UnitScriptable testUnit;
    public CardUnit selected;
    private float cooldown;
    private int[,] bigColumnMap;
    private bool isDragingItem;
    public List<Tower> enemyTower;
    public List<Tower> playerTower;
    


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
        InputManager.manager.OnSwipeEvent += SelectSquad;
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

    Vector3Int GetMousePosition()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(InputManager.manager.GetCurrentPos());
        currentTile = grid.WorldToCell(mouseWorldPos);
        return grid.WorldToCell(mouseWorldPos);
    }

    public void SelectSquad()
    {
        var current = Inputs.manager.touch.startScreenPosition.x;
        if (isDragingItem) return;
        if(current < Screen.width / 3f)
        {
            if(left.Count < 1) return;
            SendSquad(left);
        }
        else if(current < Screen.width *0.75f )
        {
            if(middle.Count < 1) return;
            SendSquad(middle);
        }
        else if(current > Screen.width *0.75f)
        {
            if(right.Count < 1) return;
            SendSquad(right);
        }
    }

    private void Update()
    {
        isDragingItem = selected;
        if (selected && playerTileMap.GetTile(GetMousePosition()))
        {
            highLight.transform.position =
                new Vector3(GetMousePosition().x + 0.5f, GetMousePosition().y, GetMousePosition().z);
            if (Inputs.manager.touch.phase == TouchPhase.Ended) SpawnSelected();
        }
        if (cooldown > 0)
            cooldown -= Time.deltaTime;
        if(Inputs.manager.touch.phase == TouchPhase.Moved) SelectSquad();
    }

    private void SendSquad(List<Unit> squad)
    {
        foreach (var unit in squad)
            unit.canGo = true;
        squad.Clear();
    }

    [ContextMenu("SpawnSelected")]
    public void SpawnSelected()
    {
        if (!selected) return;
        Spawning(selected.data);
    }

    private void Spawning(UnitScriptable unit)
    {
        var current = Instantiate(UnitPrefab, highLight.transform.position, Quaternion.identity);
        current.gameObject.name = unit.name;
        current.data = unit;
        current.isPlayer = true;
        ApplyEffectOnUnit(current, GetMousePosition());
        InkManager.instance.DecreaseInk(unit.cost);
        cooldown = 0.5f;
        var currentPos = highLight.transform.position.x;
        switch (currentPos)
        {
            case < 0.6f:
                left.Add(current);
                break;
            case < 3.5f:
                middle.Add(current);
                break;
            default:
                right.Add(current);
                break;
        }
        selected = null;
    }

    private void InitializeGridEnzo() //faut qu'on en parle à deux
    {
        bigColumnMap = new int[6, 3]; //6 petites colonnes et 3 grandes colonnes

        for (int i = 0; i < 6; i++) //on divise la grille en 3 grandes colonnes
        {
            int bigColumnIndex = i / 2; //chaque 2 colonnes forment 1 grande colonne
            for (int j = 0; j < 3; j++)
            {
                bigColumnMap[i, j] = bigColumnIndex;
            }
        }
    }

    public void ApplyEffectOnUnit(Unit unit, Vector3Int position)
    {
        //int bigColumnIndex = bigColumnMap[position.x, position.y];
        EventManager.instance.TriggerUnitPlaced(position,
            unit); //ici grâce à ça je sais quelle unité doit recevoir l'effet
    }
}