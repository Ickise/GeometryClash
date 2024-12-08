using UnityEngine;

public class GridManagerAlterantive : MonoBehaviour
{
    //je l'ai créé pour avoir l'algorithme de création des 3 grandes colonnes
    private int[,] bigColumnMap;

    private void Start()
    {
        InitializeGrid();
    }

    public void InitializeGrid()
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

    public void PlaceUnit(Unit unit, Vector3Int position)
    {
        int bigColumnIndex = bigColumnMap[position.x, position.y];
        EventManager.instance.TriggerUnitPlaced(position, unit);
    }
}