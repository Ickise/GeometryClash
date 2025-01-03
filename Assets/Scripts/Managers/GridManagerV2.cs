using System.Collections.Generic;
using UnityEngine;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class GridManagerV2 : MonoBehaviour
{
    public static GridManagerV2 instance;

    [HideInInspector] public Vector2 currentTile;
    [HideInInspector] public CardUnit selected;

    [SerializeField, Header("Settings")] private Vector2 cellSize = new Vector2(1, 1);
    [SerializeField] private int rowCountBottom = 2;

    [SerializeField] private int rowCountTop = 2;
    [SerializeField] private int gapBetweenRows = 4;

    [Header("References")] public Unit UnitPrefab;
    public UnitScriptable testUnit;

    public List<Tower> enemyTower;
    public List<Tower> playerTower;

    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject highLight;

    private Dictionary<Vector2, GameObject>
        cellPositions = new Dictionary<Vector2, GameObject>(); // dictionnaire des positions et références des cellules

    private Dictionary<int, List<GameObject>>
        columns = new Dictionary<int, List<GameObject>>(); // dictionnaire des colonnes et des cellules associées

    private Dictionary<int, List<Unit>>
        units = new Dictionary<int, List<Unit>>();

    private HashSet<Vector2> occupiedCells = new HashSet<Vector2>();

    private EventManager eventManager;

    private float cooldown;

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
        Initialize();
    }

    private void Initialize()
    {
        GenerateGrid();
        highLight = Instantiate(highLight);
        highLight.SetActive(false);
        eventManager = EventManager.instance;
        eventManager.OnUnitPlaced += PlaceUnitInColumn;
    }

    private void OnDestroy()
    {
        eventManager.OnUnitPlaced -= PlaceUnitInColumn; //désinscription à l'événement
    }

    private void Update()
    {
        PlaceUnitUpdate();
    }

    private void PlaceUnitUpdate()
    {
        if (selected)
        {
            Vector2 mousePosition = GetMousePosition();

            if (mousePosition != Vector2.zero)
            {
                highLight.SetActive(true);
                highLight.transform.position = cellPositions[mousePosition].transform.position;

                if (Inputs.manager.touch.phase == TouchPhase.Ended)
                {
                    PlaceUnit(mousePosition);
                    highLight.SetActive(false);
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
            Debug.LogWarning($"la cellule {tilePosition} est déjà occupée");
            return;
        }

        if (cellPositions.TryGetValue(tilePosition, out GameObject cell))
        {
            Cell cellComponent = cell.GetComponent<Cell>();
            if (!cellComponent.isPlayerCell)
            {
                Debug.LogWarning($"impossible de placer une unité sur la cellule {tilePosition} ");
                return;
            }
        }

        SpawnUnit(tilePosition);
        occupiedCells.Add(tilePosition);
        highLight.SetActive(false);
    }

    private void SpawnUnit(Vector2 position)
    {
        var newUnit = Instantiate(UnitPrefab, position, Quaternion.identity);
        newUnit.data = testUnit;
        newUnit.isPlayer = true;

        Debug.Log($"Unité {newUnit.data.name} placée en {position}.");
        InkManager.instance.DecreaseInk(testUnit.cost);
        selected = null;
        PlaceUnitInColumn(position, newUnit, DeterminedColumn(position));
    }

    private void GenerateGrid()
    {
        GenerateGridSection(startY: -1, rowCount: rowCountBottom,
            isPlayerSection: true); // ici on crée la grille du joueur 
        GenerateGridSection(startY: rowCountBottom + gapBetweenRows, rowCount: rowCountTop,
            isPlayerSection: false); // ici celle de l'IA
    }

    // génère une section de la grille à partir de la position de départ Y
    // le paramètre startY c'est la position de départ en Y
    // le paramètre rowCount c'est le nombre de lignes à générer
    private void GenerateGridSection(int startY, int rowCount, bool isPlayerSection)
    {
        for (int y = startY; y < startY + rowCount; y++)
        {
            // colonne 1 (x = 0 et x = 1)
            for (int x = 0; x < 2; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 0, isPlayerCell: isPlayerSection);
            }

            // colonne 2 (x = 2 et x = 3)
            for (int x = 2; x < 4; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 1, isPlayerCell: isPlayerSection);
            }

            // colonne 3 (x = 4 et x = 5)
            for (int x = 4; x < 6; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 2, isPlayerCell: isPlayerSection);
            }
        }
    }

    // permet de créer une cellule à une position donnée dans la grille
    // le paramètre position c'est la position dans la grille (x, y)
    // le paramètre columnIndex c'est l'index de la colonne à laquelle appartient la cellule
    private void CreateCell(Vector2 position, int columnIndex, bool isPlayerCell)
    {
        // calculer la position monde de la cellule (en utilisant la taille des cellules)
        Vector2 worldPosition = new Vector2(position.x * cellSize.x, position.y * cellSize.y);

        // j'instancie le prefab de la cellule 
        GameObject newCell = Instantiate(cellPrefab, worldPosition, Quaternion.identity, transform);
        newCell.name =
            $"Cell ({position.x}, {position.y})"; // ça permet juste de nommer la cellule pour la reconnaître

        Cell cellComponent = newCell.GetComponent<Cell>();
        cellComponent.isPlayerCell = isPlayerCell;

        cellPositions[position] = newCell;

        if (!columns.ContainsKey(columnIndex))
        {
            columns[columnIndex] = new List<GameObject>();
        }

        columns[columnIndex].Add(newCell);
    }

    // retourne la World position d'une cellule dans la grille
    // le paramètre worldPosition c'est la position de la cellule dans le monde (x, y)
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

    // retourne toutes les cellules d'une colonne donnée
    // le paramètre columnIndex c'est l'index de la colonne
    public List<GameObject> GetColumnCells(int columnIndex)
    {
        if (columns.ContainsKey(columnIndex))
        {
            return columns[columnIndex];
        }

        return new List<GameObject>();
    }

    public bool DoesColumnContainEnemies(int columnIndex)
    {
        if (!columns.ContainsKey(columnIndex))
        {
            Debug.LogWarning($"Colonne {columnIndex} introuvable");
            return false;
        }

        if (units[columnIndex].Count > 0)
        {
            Debug.Log($"Colonne {columnIndex} contient {units[columnIndex].Count} unité(s)");
            return true;
        }

        Debug.Log($"Colonne {columnIndex} ne contient aucune unité");
        return false;
    }

    private void PlaceUnitInColumn(Vector2 position, Unit unit, int columnIndex)
    {
        Vector2 unitPosition = unit.transform.position;

        DeterminedColumn(unitPosition);

        if (!units.ContainsKey(DeterminedColumn(unitPosition)))
        {
            units[DeterminedColumn(unitPosition)] = new List<Unit>();
        }

        units[DeterminedColumn(unitPosition)].Add(unit);

        Debug.Log($"unité ajoutée à la colonne {DeterminedColumn(unitPosition)}");
    }

    private int DeterminedColumn(Vector2 position)
    {
        if (position.x >= 0 && position.x <= 1) return 0;
        if (position.x >= 2 && position.x <= 3) return 1;
        if (position.x >= 4 && position.x <= 5) return 2;
        return -1;
    }

    public void RemoveUnitInColumn(Unit unit)
    {
        units[DeterminedColumn(unit.transform.position)].Remove(unit);
        // faire une méthode qui sera appelée par les autres scripts pour retirer une unité de son dictionnaire
    }
}