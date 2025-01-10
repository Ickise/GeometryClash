using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class PoseCase : MonoBehaviour
{
    public List<Unit> left;
    public List<Unit> middle;
    public List<Unit> right;
    [SerializeField] private bool isPlayer;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.gameObject.GetComponent<Unit>() || other.gameObject.GetComponent<Unit>().isPlayer != isPlayer ) return;
        var current = other.gameObject.transform.position.x;
        switch (current)
        {
            case < 0.5f:
                left.Add(other.gameObject.GetComponent<Unit>());
            break;
            case < 3f:
                middle.Add(other.gameObject.GetComponent<Unit>());
            break;
            default:
                right.Add(other.gameObject.GetComponent<Unit>());
            break;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(!other.gameObject.GetComponent<Unit>() || !(left.Contains(other.gameObject.GetComponent<Unit>()) || middle.Contains(other.gameObject.GetComponent<Unit>()) || right.Contains(other.gameObject.GetComponent<Unit>())) ) return;
        var current = other.gameObject.GetComponent<Unit>();
        if(left.Contains(current)) left.Remove(current);
        if(middle.Contains(current)) middle.Remove(current);
        if(right.Contains(current)) right.Remove(current);
    }
}
