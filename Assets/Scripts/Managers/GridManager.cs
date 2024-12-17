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

    public Transform enemyTower;
    public Transform playerTower;
    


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
        if(current < Screen.width / 3f)
        {
            print("left");
            SendSquad(left);
        }
        else if(current < Screen.width *0.75f )
        {
            print("middle");
            SendSquad(middle);
        }
        else if(current > Screen.width *0.75f)
        {
            print("right");
            SendSquad(right);
        }
    }

    private void Update()
    {
        if (selected && playerTileMap.GetTile(GetMousePosition()))
            highLight.transform.position =
                new Vector3(GetMousePosition().x + 0.5f, GetMousePosition().y, GetMousePosition().z);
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
        Spawing(selected.data);
    }

    private void Spawing(UnitScriptable unit)
    {
        var current = Instantiate(UnitPrefab, highLight.transform.position, Quaternion.identity);
        current.gameObject.name = unit.name;
        current.data = unit;
        current.isPlayer = true;
        ApplyEffectOnUnit(current, GetMousePosition());
        InkManager.instance.DecreaseInk(unit.cost);
        cooldown = 0.5f;
        middle.Add(current);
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