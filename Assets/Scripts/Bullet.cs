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
    public float speed;

    private void Start()
    {
        GetComponent<SpriteRenderer>().color = isPlayer ? new Color32(115,140,237,255) : new Color32(237,115,115,255);
        Destroy(gameObject, 5 + 5/speed);
    }

    void Update()
    {
        var step = Time.deltaTime * speed;
        if(target == null) Destroy(gameObject);
        transform.position = Vector3.MoveTowards(transform.position, target.pos(), step);
        if(transform.position != target?.pos()) return;
        target?.TakeDamage(damage, area);
        Destroy(gameObject);
        
    }
}
