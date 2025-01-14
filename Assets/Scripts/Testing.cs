using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Testing : MonoBehaviour
{
    [SerializeField] private List<Tower> toReset;

    public void Resetting()
    {
        foreach (var tower in toReset)
        {
            tower.TakeDamage(-750);
        }
    }
}
