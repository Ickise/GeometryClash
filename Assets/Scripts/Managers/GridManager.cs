using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
    public bool isDragingItem;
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
        InputManager.manager.OnSwipeEvent += SelectSquad;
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
        //isDragingItem = selected;
        if (selected && playerTileMap.GetTile(GetMousePosition()))
        {
            highLight.transform.position = GetMousePosition();
            if (Inputs.manager.touch.phase == TouchPhase.Ended) SpawnSelected();
        }
        else if (Inputs.manager.touch.phase == TouchPhase.Ended) selected = null;
        if (cooldown > 0)
            cooldown -= Time.deltaTime;
        if(Inputs.manager.touch.phase == TouchPhase.Moved) SelectSquad();
    }

    private void SendSquad(List<Unit> squad)
    {
        foreach (var unit in squad)
        {
            unit.squad = new List<Unit>(squad);
            unit.ResetTarget();
            unit.col = squad == left ? Column.left : squad == middle ? Column.middle : Column.right;
        }
        squad.Clear();
    }
    
    public void SpawnSelected()
    {
        if (!selected) return;
        isDragingItem = false;
        Spawning(selected.data);
    }

    private void Spawning(UnitScriptable unit)
    {
        var current = Instantiate(UnitPrefab, highLight.transform.position, Quaternion.identity);
        current.gameObject.name = unit.name;
        current.data = unit;
        current.isPlayer = true;
        ApplyEffectOnUnit(current, GetMousePosition(), 1);
        InkManager.instance.DecreaseInk(unit.cost);
        cooldown = 0.5f;
        var currentPos = highLight.transform.position.x;
        switch (currentPos)
        {
            case < 0.5f:
                left.Add(current);
                break;
            case < 3f:
                middle.Add(current);
                break;
            default:
                right.Add(current);
                break;
        }
        selected = null;
    }
    
    public void ApplyEffectOnUnit(Unit unit, Vector3Int position, int columnIndex)
    {
        //int bigColumnIndex = bigColumnMap[position.x, position.y];
    //    EventManager.instance.TriggerUnitPlaced(position, unit, columnIndex); //ici grâce à ça je sais quelle unité doit recevoir l'effet
    }
}