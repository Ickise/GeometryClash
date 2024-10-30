using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public static GridManager gridManager;

    private List<Tile> tiles;
    private Tilemap tileMap;

    private void Awake()
    {
        if (gridManager != null)
            Destroy(this);
        else gridManager = this;
        tileMap = GetComponentInChildren<Tilemap>() ? GetComponentInChildren<Tilemap>() : new Tilemap();
    }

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
    
    public Tile GetTileAt(Vector2Int position)
    {
        return tileMap.GetTile<Tile>((Vector3Int)position);;
    }
    
}
