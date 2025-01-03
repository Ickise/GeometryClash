using System.Collections.Generic;
using UnityEngine;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class GridManagerV2 : MonoBehaviour
{
    public static GridManagerV2 instance;

    [SerializeField, Header("Grid Settings")]
    private GameObject cellPrefab;

    [SerializeField] private Vector2 cellSize = new Vector2(1, 1);

    [Header("Grid Dimensions")] [SerializeField]
    private int rowCountBottom = 2;

    [SerializeField] private int rowCountTop = 2;
    [SerializeField] private int gapBetweenRows = 3;

    private Dictionary<Vector2, GameObject> cellPositions = new Dictionary<Vector2, GameObject>();
    private Dictionary<int, List<GameObject>> columns = new Dictionary<int, List<GameObject>>();
    private Dictionary<int, List<Unit>> units = new Dictionary<int, List<Unit>>();
    private HashSet<Vector2> occupiedCells = new HashSet<Vector2>();

    private EventManager eventManager;

    public Vector2 currentTile;
    [SerializeField] public GameObject highLight;
    [SerializeField] public Unit UnitPrefab;
    [SerializeField] public UnitScriptable testUnit;
    public CardUnit selected;
    private float cooldown;
    private bool isDraggingItem;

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

    private void Start()
    {
        GenerateGrid();
        highLight = Instantiate(highLight);
        eventManager = EventManager.instance;
        eventManager.OnUnitPlaced += OnUnitPlaced;
    }

    private void OnDestroy()
    {
        eventManager.OnUnitPlaced -= OnUnitPlaced;
    }

    private void Update()
    {
        isDraggingItem = selected;

        if (selected)
        {
            Vector2 mousePosition = GetMousePosition();

            if (mousePosition != Vector2.zero)
            {
                highLight.transform.position = mousePosition;

                if (Inputs.manager.touch.phase == TouchPhase.Ended)
                {
                    PlaceUnit(mousePosition);
                }
            }
        }

        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }
    }

    private Vector2 GetMousePosition()
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(InputManager.manager.GetCurrentPos());

        Vector2? cellPosition = GetCellPosition(mouseWorldPos);
        if (cellPosition.HasValue && !occupiedCells.Contains(cellPosition.Value)) 
        {
            currentTile = cellPosition.Value;
            return currentTile;
        }

        return Vector2.zero;
    }

    private void PlaceUnit(Vector2 tilePosition)
    {
        if (occupiedCells.Contains(tilePosition))
        {
            Debug.LogWarning($"Cellule {tilePosition} déjà occupée.");
            return;
        }

        SpawnUnit(tilePosition);
        occupiedCells.Add(tilePosition); 
    }

    private void SpawnUnit(Vector2 position)
    {
        var newUnit = Instantiate(UnitPrefab, position, Quaternion.identity);
        newUnit.data = testUnit; 
        newUnit.isPlayer = true;

        Debug.Log($"Unité {newUnit.data.name} placée en {position}.");
        InkManager.instance.DecreaseInk(testUnit.cost);
        selected = null;
    }

    private Vector2? GetCellPosition(Vector2 worldPosition)
    {
        foreach (var cellPosition in cellPositions.Keys)
        {
            GameObject cell = cellPositions[cellPosition];
            Vector2 cellWorldPos = cell.transform.position;

            float halfCellWidth = cellSize.x / 2;
            float halfCellHeight = cellSize.y / 2;

            if (worldPosition.x >= cellWorldPos.x - halfCellWidth &&
                worldPosition.x <= cellWorldPos.x + halfCellWidth &&
                worldPosition.y >= cellWorldPos.y - halfCellHeight &&
                worldPosition.y <= cellWorldPos.y + halfCellHeight)
            {
                return cellPosition;
            }
        }

        return null;
    }

    private void GenerateGrid()
    {
        GenerateGridSection(startY: 0, rowCount: rowCountBottom);
        GenerateGridSection(startY: rowCountBottom + gapBetweenRows, rowCount: rowCountTop);
    }

    private void GenerateGridSection(int startY, int rowCount)
    {
        for (int y = startY; y < startY + rowCount; y++)
        {
            for (int x = 0; x < 2; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 0);
            }

            for (int x = 2; x < 4; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 1);
            }

            for (int x = 4; x < 6; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 2);
            }
        }
    }

    private void CreateCell(Vector2 position, int columnIndex)
    {
        Vector2 worldPosition = new Vector2(position.x * cellSize.x, position.y * cellSize.y);

        GameObject newCell = Instantiate(cellPrefab, worldPosition, Quaternion.identity, transform);
        newCell.name = $"Cell ({position.x}, {position.y})";

        cellPositions[position] = newCell;

        if (!columns.ContainsKey(columnIndex))
        {
            columns[columnIndex] = new List<GameObject>();
        }

        columns[columnIndex].Add(newCell);
    }

    private void OnUnitPlaced(Vector3Int position, Unit unit, int columnIndex)
    {
        Vector2 unitPosition = unit.transform.position;

        int column = -1;
        if (unitPosition.x >= 0 && unitPosition.x <= 1)
        {
            column = 0;
        }
        else if (unitPosition.x >= 2 && unitPosition.x <= 3)
        {
            column = 1;
        }
        else if (unitPosition.x >= 4 && unitPosition.x <= 5)
        {
            column = 2;
        }
        else
        {
            Debug.LogWarning($"Position {unitPosition} en dehors des colonnes définies.");
            return;
        }

        if (!units.ContainsKey(column))
        {
            units[column] = new List<Unit>();
        }

        units[column].Add(unit);

        Debug.Log($"Unité ajoutée à la colonne {column}.");
    }
}
