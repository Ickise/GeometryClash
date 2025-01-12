using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Unit : MonoBehaviour, IDamageable
{
    [HideInInspector] public UnitScriptable data;
    private Vector3 currentTarget;
    private SpriteRenderer sprite;
    private float timer;
    private float life;
    public bool isPlayer;
    public bool canGo;
    private Tower attackingTower;
    private float regenerationTimer;
    public float squadSpeed { private set; get; }
    public Column col;
    public List<Unit> squad;
    private IDamageable target;
    public List<Unit> targetedBy;
    public List<Unit> blockedBy;
    public List<Unit> blocking;
    [SerializeField] private Slider lifeSlider;
    [SerializeField] private Slider powerSlider;
    [SerializeField] private Image coolDownImage;
    [SerializeField] private ParticleSystem hurted;
    [SerializeField] private ParticleSystem regenarate;
    [SerializeField] private ParticleSystem poisoned;
    [SerializeField] private Bullet bullet;
    [SerializeField] private ParticleSystem shortRangeAttack;
    public float costReduction;
    public float bonusDamage;
    public float bonusAttackSpeed;
    public float bonusSpeed;
    public float bonusHealth;

    private GridManager grid;
    public bool sent;
    
    public bool CheckPlayer(bool currentPlayer)
    {
        return currentPlayer == isPlayer;
    }

    public bool CheckLine(Column currentCol)
    {
        return col == currentCol;
    }


    private void Start()
    {
        grid = GridManager.gridManager;
        sprite = GetComponent<SpriteRenderer>();
        life = data.life;
        if(data.visual) sprite.sprite = data.visual;
        sprite.color = isPlayer ? new Color32(115,140,237,255) : new Color32(237,115,115,255);
        canGo = false;
        lifeSlider.maxValue = life;
        lifeSlider.value = life;
        if (!isPlayer)
        {
            var vector3 = shortRangeAttack.gameObject.transform.position;
            vector3.y = 2;
            shortRangeAttack.gameObject.transform.position = vector3;
        }
        gameObject.layer = isPlayer ? LayerMask.NameToLayer("UnitsPlayer") : LayerMask.NameToLayer("UnitsIA");
        powerSlider.gameObject.SetActive(data.ability != Ability.none);
        UpdateLifeUI();
    }

    public  void ResetTarget(bool resetCanGo = true)
    {
        canGo = resetCanGo;
        currentTarget =   new Vector3(0,isPlayer ? 10: -10,0);
        squadSpeed = squad.Sum(unit => unit.data.moveSpeed) / squad.Count ;
        squadSpeed += squadSpeed * bonusSpeed;
        foreach (var unit in blockedBy)
        {
            if(Mathf.Approximately(transform.position.y, unit.transform.position.y) && squad.Contains(unit) && blockedBy.Contains(unit))
            {
                blockedBy.Remove(unit);
                blocking.Remove(this);
            }
        }
    }

    private void CheckRange()
    {
        var start =new Vector2(transform.position.x, transform.position.y + (isPlayer ? 0.75f : -0.75f));
        var start2 =new Vector2(transform.position.x+1, transform.position.y + (isPlayer ? 0.75f : -0.75f));
        var start3 =new Vector2(transform.position.x-1, transform.position.y + (isPlayer ? 0.75f : -0.75f));
        var layer = LayerMask.NameToLayer("UnitsIA");
        RaycastHit2D hit = Physics2D.Raycast(start, isPlayer ? Vector2.up : -Vector2.up, data.attackDistance - 0.75f); 
        RaycastHit2D hit2 = Physics2D.Raycast(start2, isPlayer ? Vector2.up : -Vector2.up, data.attackDistance - 0.75f); 
        RaycastHit2D hit3 = Physics2D.Raycast(start3, isPlayer ? Vector2.up : -Vector2.up, data.attackDistance - 0.75f);

        if (Check(hit) || Check(hit2) || Check(hit3)) return;
        if(blockedBy.Count > 0) canGo = false;
        else
        {
            canGo = true;
            target = null;
        }
    }

    private bool Check(RaycastHit2D hit)
    {
        if (!hit) return false;
            if (!hit.collider.gameObject.GetComponent(typeof(IDamageable))|| hit.collider.gameObject.GetComponent<IDamageable>().CheckPlayer(isPlayer)) return false;
            var entity = hit.collider.gameObject.GetComponent<IDamageable>();
            if (!entity.CheckLine(col)) return false;
            if(hit.collider.gameObject.GetComponent<Tower>() && hit.collider.gameObject.GetComponent<Tower>().dead)
            {
                canGo = true;
                target = null;
                return false;
            }
            target = entity;
            if(hit.collider.gameObject.GetComponent<Unit>())
            {
                var unit = hit.collider.gameObject.GetComponent<Unit>();
                unit.targetedBy.Add(this);
                if(!blockedBy.Contains(unit)) blockedBy.Add(unit);
                if(!unit.blocking.Contains(this)) unit.blocking.Add(this);
            }
            foreach (var unit in squad) unit.canGo = false;
            return true;
    }

    private void Update()
    {
        
        CheckRange();
        Move();
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            coolDownImage.fillAmount = timer / data.attackSpeed - data.attackSpeed * bonusAttackSpeed;
        } 
        else if (target != null) Attacking();
        if (regenerationTimer > 0)
        {
            regenerationTimer -= Time.deltaTime;
            powerSlider.value = regenerationTimer;    
        }
    }

    private void Move()
    {
        var step = squadSpeed * Time.deltaTime;
        if (canGo && squad.All(x => x.target == null)) transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, currentTarget.y), step);
        switch (isPlayer)
        {
            case true when transform.position.y > grid.TowerPos(isPlayer):
                InkManager.instance.IncreaseInk(data.cost, isPlayer);
                Death();
                break;
            case false when transform.position.y < grid.TowerPos(isPlayer):
                InkManager.instance.IncreaseInk(data.cost, isPlayer);
                Death();
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if(!other.GetComponent<IDamageable>().CheckLine(col)) return;
        if (other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer == isPlayer) return;
        if (squad.Contains(other.gameObject.GetComponent<Unit>()))
        {
            canGo = false;
            return;
        }
        if(other.GetComponent<Tower>() && other.GetComponent<Tower>().dead) return;
        if(other.GetComponent<Unit>() && ((other.transform.position.y < transform.position.y && isPlayer) || (other.transform.position.y > transform.position.y && !isPlayer)))
        {
            if(!blocking.Contains(other.GetComponent<Unit>())) blocking.Add(other.GetComponent<Unit>());
        }
        else if (other.GetComponent<Unit>())
        {
            if(!blockedBy.Contains(other.GetComponent<Unit>())) blockedBy.Add(other.GetComponent<Unit>());
        }
        if((other.transform.position.y < transform.position.y && isPlayer) || (other.transform.position.y > transform.position.y && !isPlayer)) return;
        foreach (var unit in squad)
        {
            unit.canGo = false;
        }
    }
    

    public void TakeDamage(float damage, Vector2 area = new Vector2())
    {
        if(data.ability != Ability.Shield && squad.Any(x => x.data.ability == Ability.Shield))
        {
            squad.Find(x => x.data.ability == Ability.Shield).TakeDamage(damage);
            return;
        }
        life -= damage;
        if(area.x > 1)
        {
            if(isPlayer) foreach (var unit in squad.Where(unit => Mathf.Approximately(transform.position.x, unit.transform.position.x) && unit.CheckLine(col))) unit.TakeDamage(damage);
        }

        if (area.y > 1)
        {
            foreach (var unit in squad.Where(unit => Mathf.Approximately(transform.position.y, unit.transform.position.y) && !Mathf.Approximately(transform.position.y, unit.transform.position.y) && unit.CheckLine(col))) unit.TakeDamage(damage);
        }
        hurted.Play();
        //transform.DOShakePosition(0.1f);
        UpdateLifeUI();
        if (life <= 0) Death();
        switch (data.ability)
        {
            case Ability.Poison:
                print("Poison");
                break;
            case Ability.Shield:
                print("Shield");
                break;
            case Ability.none:
                break;
            case Ability.Regeneration:
                if (regenerationTimer <= 0) RegenerateSquad();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
    }

    private void UpdateLifeUI()
    {
        lifeSlider.gameObject.SetActive(!(life >= data.life));
        lifeSlider.value = life;
        if(life >= data.life- data.life*0.1f) lifeSlider.fillRect.gameObject.GetComponent<Image>().color = Color.green;
        else if(life >= (float)data.life/2) lifeSlider.fillRect.gameObject.GetComponent<Image>().color = Color.yellow;
        else lifeSlider.fillRect.gameObject.GetComponent<Image>().color = Color.red;
    }

    void Death()
    {
        foreach (var unit in squad.Where(unit => unit != this))
        {
            unit.squad.Remove(this);
            unit.ResetTarget();
        }
        foreach (var unit in targetedBy)
        {
            unit.squad.Remove(this);
            unit.ResetTarget();
        }

        foreach (var unit in blocking)
        {
            unit.blockedBy.Remove(this);
        }
        grid.DestroyUnit(this);
        Destroy(gameObject);
    }

    void RegenerateSquad()
    {
        foreach (var unit in squad) 
            unit.Regenarate();
    }

    public void Regenarate(int bonus = 30, bool percent = false )
    {
        if (life + (percent?  bonus : data.life*bonus) < data.life) life += (percent?  bonus : data.life*bonus);
        else life = data.life;
        regenarate.Play();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if ((other.gameObject.GetComponent<Tower>() && other.gameObject.GetComponent<Tower>().isPlayer == isPlayer)) return;
        if (!other.gameObject.GetComponent(typeof(IDamageable))) return;
        if(blockedBy.Contains(other.GetComponent<Unit>()))
        {
            blockedBy.Remove(other.GetComponent<Unit>());
            other.GetComponent<Unit>().blocking.Remove(this);
        }
        foreach (var unit in squad) unit.ResetTarget();
    }

    private void Attacking()
    {
        if(target == null) return;
        timer = data.attackSpeed - data.attackSpeed * bonusAttackSpeed;
        if(attackingTower && attackingTower.dead) return;
        if(data.type == Type.ranger) Shooting();
        else
        {
            shortRangeAttack.Play();
            target.TakeDamage(data.attack + data.attack * bonusDamage, data.AttackArea);
        }
    }

    private void Shooting()
    {
        var attack = Instantiate(bullet, transform.position, quaternion.identity);
        attack.damage = data.attack + data.attack * bonusDamage;
        attack.area = data.AttackArea;
        attack.target = target;
        attack.isPlayer = isPlayer;
        attack.speed = data.attackSpeed + data.attackSpeed * bonusAttackSpeed;
    }
    public Vector3 pos() => transform.position;
}

public enum Column
{
    left,
    middle,
    right,
}