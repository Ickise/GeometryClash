using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public IDamageable target;
    public float damage;
    public bool isPlayer;
    public Vector2 area;

    private void Start()
    {
        GetComponent<SpriteRenderer>().color = isPlayer ? Color.blue : Color.red;
    }

    void Update()
    {
        float step = Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.pos(), step);
        if(transform.position != target.pos()) return;
        target.TakeDamage(damage, area);
        Destroy(gameObject);
        
    }
}
