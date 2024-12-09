using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour, IDamageable
{
    [HideInInspector] public UnitScriptable data;
    private Transform currentTarget;
    private SpriteRenderer sprite;
    [SerializeField] private float coolDown = 2;
    private float timer;
    private float life;
    public bool isPlayer;
    public bool canGo;


    private void Start()
    {
        currentTarget = isPlayer ? GridManager.gridManager.enemyTower : GridManager.gridManager.playerTower;
        sprite = GetComponent<SpriteRenderer>();
        life = data.life;
    }

    void Update()
    {
        var step = 5 * Time.deltaTime;
        if (currentTarget && canGo)
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector2(transform.position.x, currentTarget.position.y), step);
        if (timer <= 0) return;
        timer -= Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (timer <= 0) timer = coolDown;
        currentTarget = null;
        if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if (other.gameObject.GetComponent<Unit>() && other.gameObject.GetComponent<Unit>().isPlayer == isPlayer) return;
        if (other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer == isPlayer) return;
        canGo = false;
        other.gameObject.GetComponent<IDamageable>().TakeDamage(data.damage);
    }

    public void TakeDamage(float damage)
    {
        life -= damage;
        if (life <= 0) Destroy(gameObject, 0.5f);
        var color = sprite.color;
        color.a = life / data.life;
        sprite.color = color;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        currentTarget = GridManager.gridManager.enemyTower;
        canGo = true;
    }
}