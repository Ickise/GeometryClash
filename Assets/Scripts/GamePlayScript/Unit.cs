using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Unit : MonoBehaviour, IDamageable
{
    [HideInInspector]public UnitScriptable data;
    private Transform currentTarget;
    private SpriteRenderer sprite;
    [SerializeField] private float coolDown = 2;
    private float timer;
    private float life;
    public bool isPlayer;
    public bool canGo;


    private void Start()
    {
        currentTarget = GridManager.gridManager.enemyTower;
        sprite = GetComponent<SpriteRenderer>();
        life = data.life;
    }

    void Update()
    {
        var step =  5 * Time.deltaTime;
        if(currentTarget!= null && canGo)
            transform.position = Vector3.MoveTowards(transform.position, new Vector2(transform.position.x, currentTarget.position.y), step);
        if (timer <= 0) return;
        timer -= Time.deltaTime;
    }
    
    
    private void OnCollisionStay2D (Collision2D other)
    {
        if (timer <= 0) timer = coolDown;
        currentTarget = null;
        if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if(other.gameObject.GetComponent<Unit>() && other.gameObject.GetComponent<Unit>().isPlayer) return;
        other.gameObject.GetComponent<IDamageable>().TakeDamage(data.damage);
    }

    public void TakeDamage(float damage)
    {
        life -= damage;
        if(life<= 0) Destroy(gameObject, 0.5f);
        var color = sprite.color;
        color.a = life / data.life;
        sprite.color = color;
    }
    
    
    private void OnCollisionExit2D(Collision2D other)
    {
        currentTarget = GridManager.gridManager.enemyTower;
    }
}
