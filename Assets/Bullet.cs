using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public IDamageable target;
    public float damage;
    public Vector2 area;
    
    void Update()
    {
        float step = 0.25f * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.pos(), step);
        if(transform.position != target.pos()) return;
        target.TakeDamage(damage);
        Destroy(gameObject);
            
            
    }
}
