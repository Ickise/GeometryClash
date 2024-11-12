using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class CollectionLibrary : MonoBehaviour
{
    private List<UnitScriptable> allUnits = new();
    [SerializeField] private CardShow cardShow;
    [SerializeField] private Transform layout;

    private void Awake()
    {
        ListAllUnits();
        foreach (var elem in allUnits)
        {
            var current = Instantiate(cardShow, layout);
            current.data = elem;
        }
    }
    
    
    

    private void ListAllUnits()
    {
        if (!AssetDatabase.IsValidFolder($"Assets/ScriptableObjects/Units")) return;
        var filePaths = Directory.GetFiles($"Assets/ScriptableObjects/Units");
        if (filePaths.Length <= 0) return;
        foreach (var t in filePaths)
        {
            var obj = AssetDatabase.LoadAssetAtPath(t, typeof(UnitScriptable));
            if (obj is not UnitScriptable asset) continue;
            if (!allUnits.Contains(asset)) allUnits.Add(asset);
        }
    }
}
