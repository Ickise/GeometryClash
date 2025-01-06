using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitScriptable : ScriptableObject 
{

public string name;
public Type type;
public int cost;
public int life;
public float attack;
public float attackSpeed;
public float attackDistance;
public Vector2 AttackArea;
public float moveSpeed;
public int shots;
public float RechargeTime;
public Ability ability;
public rarity rarity;
public int currentLevel;
public int number;
public int needForLevel;
public int maxLevel;
public Sprite visual;
public bool isUnlocked;
public bool alwaysUnlocked;
public string note;
public string noteDev;
}
