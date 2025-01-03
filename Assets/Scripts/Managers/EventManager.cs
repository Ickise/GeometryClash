using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager instance;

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

    public event Action<Vector3Int, Unit, int> OnUnitPlaced; //évenement déclenché par l'événement d'après ce qui permet de savoir l'unité placé à quel endroit et quelle unité

    public void TriggerUnitPlaced(Vector3Int position, Unit unit, int columnIndex)
    {
        OnUnitPlaced?.Invoke(position, unit, columnIndex);
    }
}