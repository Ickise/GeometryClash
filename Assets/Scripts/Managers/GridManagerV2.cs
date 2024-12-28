using System.Collections.Generic;
using UnityEngine;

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

    private Dictionary<Vector2, GameObject>
        cellPositions = new Dictionary<Vector2, GameObject>(); // dictionnaire des positions et références des cellules

    private Dictionary<int, List<GameObject>>
        columns = new Dictionary<int, List<GameObject>>(); // dictionnaire des colonnes et des cellules associées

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
    }

    private void GenerateGrid()
    {
        GenerateGridSection(startY: 0, rowCount: rowCountBottom);
        GenerateGridSection(startY: rowCountBottom + gapBetweenRows, rowCount: rowCountTop);
    }

    // génère une section de la grille à partir de la position de départ Y
    // le paramètre startY c'est la position de départ en Y
    // le paramètre rowCount c'est le nombre de lignes à générer
    private void GenerateGridSection(int startY, int rowCount)
    {
        for (int y = startY; y < startY + rowCount; y++)
        {
            // colonne 1 (x = 0 et x = 1)
            for (int x = 0; x < 2; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 0);
            }

            // colonne 2 (x = 2 et x = 3)
            for (int x = 2; x < 4; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 1);
            }

            // colonne 3 (x = 4 et x = 5)
            for (int x = 4; x < 6; x++)
            {
                CreateCell(new Vector2(x, y), columnIndex: 2);
            }
        }
    }

    // permet de créer une cellule à une position donnée dans la grille
    // le paramètre position c'est la position dans la grille (x, y)
    // le paramètre columnIndex c'est l'index de la colonne à laquelle appartient la cellule
    private void CreateCell(Vector2 position, int columnIndex)
    {
        // calculer la position du monde de la cellule (en utilisant la taille des cellules)
        Vector2 worldPosition = new Vector2(position.x * cellSize.x, position.y * cellSize.y);

        // j'instancie le prefab de la cellule 
        GameObject newCell = Instantiate(cellPrefab, worldPosition, Quaternion.identity, transform);
        newCell.name =
            $"Cell ({position.x}, {position.y})"; // ça permet juste de nommer la cellule pour la reconnaître

        cellPositions[position] = newCell;

        if (!columns.ContainsKey(columnIndex))
        {
            columns[columnIndex] = new List<GameObject>();
        }

        columns[columnIndex].Add(newCell);
    }

    // retourne la World position d'une cellule dans la grille
    // le paramètre gridPosition c'est la position de la cellule dans la grille (x, y)
    public Vector2 GetCellPosition(Vector2 gridPosition)
    {
        if (cellPositions.ContainsKey(gridPosition))
        {
            return cellPositions[gridPosition].transform.position;
        }

        return Vector2.zero;
    }

    // pas sûr qu'elle soit utile
    public List<Vector2> GetColumnCellPositions(int columnIndex)
    {
        List<Vector2> positions = new List<Vector2>();

        if (columns.ContainsKey(columnIndex))
        {
            foreach (GameObject cell in columns[columnIndex])
            {
                // je récupère la position dans la grille en recherchant dans cellPositions
                foreach (var entry in cellPositions)
                {
                    if (entry.Value == cell)
                    {
                        positions.Add(entry.Key); // entry.Key contient la position (x, y)
                        break;
                    }
                }
            }
        }

        return positions;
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

        List<Unit> unitsInColumn = new List<Unit>();

        int minX = columnIndex * 2;
        int maxX = minX + 1;

        foreach (Unit unit in FindObjectsOfType<Unit>()) //méthode provisoire pour récupérer les unités. Le mieux serait d'avoir 3 list d'unités
        // dans lesquelles nous ajoutons ou enlevons des unités à chaque fois qu'on en pose ou qu'on enlève des unités.
        {
            Vector2 unitPosition = unit.transform.position;

            if (unitPosition.x >= minX && unitPosition.x <= maxX &&
                unitPosition.y >= 0 && unitPosition.y <= 6)
            {
                unitsInColumn.Add(unit);
            }
        }

        if (unitsInColumn.Count > 0)
        {
            Debug.Log($"Colonne {columnIndex} contient {unitsInColumn.Count} unité(s)");
            return true;
        }

        Debug.Log($"Colonne {columnIndex} ne contient aucune unité");
        return false;
    }
}