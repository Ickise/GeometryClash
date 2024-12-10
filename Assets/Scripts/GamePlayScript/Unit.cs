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
    private bool attackingTower;


    private void Start()
    {
        currentTarget = isPlayer ? GridManager.gridManager.enemyTower : GridManager.gridManager.playerTower;
        sprite = GetComponent<SpriteRenderer>();
        life = data.life;
        sprite.color = isPlayer ? Color.blue : Color.red;
    }

    void Update()
    {
        var step = 5 * Time.deltaTime;
        if (currentTarget && canGo)
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector2(transform.position.x, currentTarget.position.y), step);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if (other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer == isPlayer) return;
        currentTarget = null;
        if (other.gameObject.GetComponent<Unit>() && other.gameObject.GetComponent<Unit>().isPlayer == isPlayer) return;
        if (other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer != isPlayer) attackingTower = true;
        canGo = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if (other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer == isPlayer) return;
        if (other.gameObject.GetComponent<Unit>() && other.gameObject.GetComponent<Unit>().isPlayer == isPlayer) return;
        /*
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            return;
        }
        timer = coolDown;
        */
        other.gameObject.GetComponent<IDamageable>().TakeDamage(data.damage);
        print(other.name);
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
        currentTarget = isPlayer ? GridManager.gridManager.enemyTower : GridManager.gridManager.playerTower;
        if(!attackingTower)canGo = true;
    }
}