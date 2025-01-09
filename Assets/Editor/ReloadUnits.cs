using System;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEditor;
public class ReloadUnits : Editor
{
    [MenuItem("UnitsEditor/Refresh #R")]
    private static void Refresh()
    {
        if (!AssetDatabase.IsValidFolder($"Assets/Units"))
            AssetDatabase.CreateFolder("Assets", "Units");
        if(!AssetDatabase.LoadAssetAtPath("Assets/ScriptableObjects/Units/UnitSheet.csv", typeof(TextAsset)))
        {
            Debug.Log("ERROR : no unit sheet found");
            return;
        }
        var dataset = (TextAsset)AssetDatabase.LoadAssetAtPath("Assets/ScriptableObjects/Units/UnitSheet.csv", typeof(TextAsset)) ;
        var dataLines = dataset.text.Split('\n');
        var dataCol =dataset.text.Split(';');
        if (dataLines.Length < 1 || dataCol.Length < 1) return;
        using (var sw =File.CreateText("Assets/ScriptableObjects/Units/UnitScriptable.cs"))
        {
            sw.WriteLine("using System.Collections;\nusing System.Collections.Generic;\nusing UnityEngine;\n\npublic class UnitScriptable : ScriptableObject \n{\n");
            for (var i = 0; i < dataLines[0].Split(";").Length; i++) { sw.WriteLine("public " + $"{dataLines[1].Split(";")[i]} " +  $"{dataLines[0].Split(";")[i]}" + ";"); }
            sw.WriteLine("}");
        }
        for(var i = 2; i < dataLines.Length-1; i++) {
            var data = dataLines[i].Split(';');
            if(data[0] == null ||data[0] == " ") return;
            var newUnit = CreateInstance<UnitScriptable>();
            for (var y = 0; y < dataLines[i].Split(";").Length-1; y++)
            {
                var currentVariable = newUnit.GetType().GetField(dataLines[0].Split(";")[y]);
                var type = currentVariable.FieldType;
                if (type == typeof(string))
                    currentVariable.SetValue(newUnit, $"{(dataLines[i].Split(";")[y])}"); 
                if (type == typeof(int))
                    currentVariable.SetValue(newUnit, int.Parse($"{(dataLines[i].Split(";")[y])}", NumberStyles.Integer)); 
                if (type == typeof(float))
                    currentVariable.SetValue(newUnit, float.Parse($"{(dataLines[i].Split(";")[y])}", NumberStyles.Float));
                if (type == typeof(bool))
                    currentVariable.SetValue(newUnit, bool.Parse($"{(dataLines[i].Split(";")[y])}"));
                if (type == typeof(Vector2))
                    currentVariable.SetValue(newUnit, new Vector2(float.Parse($"{dataLines[i].Split(";")[y].Split("|")[0]}", NumberStyles.Float), float.Parse($"{dataLines[i].Split(";")[y].Split("|")[1]}", NumberStyles.Float))); 
                if (type == typeof(rarity))
                    currentVariable.SetValue(newUnit, Enum.Parse(typeof(rarity),$"{(dataLines[i].Split(";")[y])}"));
                if (type == typeof(Ability))
                    currentVariable.SetValue(newUnit, Enum.Parse(typeof(Ability),$"{(dataLines[i].Split(";")[y])}"));
                if (type == typeof(Type))
                    currentVariable.SetValue(newUnit, Enum.Parse(typeof(Type),$"{(dataLines[i].Split(";")[y])}"));
                if (type == typeof(Details))
                    currentVariable.SetValue(newUnit, Enum.Parse(typeof(Details),$"{(dataLines[i].Split(";")[y])}"));
                if (type == typeof(Sprite))
                {
                    if (!AssetDatabase.LoadAssetAtPath($"Assets/Art/Sprites/{(dataLines[i].Split(";")[y])}.png", typeof(Sprite))) continue;
                    currentVariable.SetValue
                        (newUnit, AssetDatabase.LoadAssetAtPath($"Assets/Art/Sprites/{(dataLines[i].Split(";")[y])}.png", typeof(Sprite)));
                }
            }
            AssetDatabase.CreateAsset(newUnit, $"Assets/ScriptableObjects/Units/{data[0]}.asset");
        }
        AssetDatabase.Refresh();
    }
    
    
    [MenuItem("UnitsEditor/Delete All Units")]
    private static void DeleteAllUnits()
    {
        if (!AssetDatabase.IsValidFolder($"Assets/ScriptableObjects/Units")) return;
        var info = new DirectoryInfo("Assets/ScriptableObjects/Units");
        var fileInfo = info.GetFiles();
        foreach (var file in fileInfo)
            if(file.Extension is ".asset" or ".meta")
               File.Delete(file.FullName);
        AssetDatabase.Refresh();
    }
    
}
