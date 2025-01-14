using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class GridManager : MonoBehaviour
{
    public static GridManager gridManager;
    private Grid grid;
    private List<Tile> tiles;
    [SerializeField] private Tilemap playerTileMap;
    [SerializeField] private Tilemap enemyTileMap;
    [SerializeField] private InkUI inkUi;
    public Vector3Int currentTile;
    [SerializeField] public Vector2 previousMousePos;
    [SerializeField] public GameObject highLight;
    [SerializeField] public GameObject placementPreview;
    [SerializeField] public Unit UnitPrefab;
    [SerializeField] public UnitScriptable testUnit;

    public CardUnit selected;

    //private float cooldown;
    public bool isDragingItem;

    public List<Tower> enemyTower;
    public List<Tower> playerTower;

    public List<Unit> left = new();
    public List<Unit> middle = new();
    public List<Unit> right = new();

    public List<Unit> IAleft = new();
    public List<Unit> IAmiddle = new();
    public List<Unit> IAright = new();

    private List<Unit> playerUnitLeft = new();
    private List<Unit> playerUnitMiddle = new();
    private List<Unit> playerUnitRight = new();

    private List<Unit> iaUnitLeft = new();
    private List<Unit> iaUnitMiddle = new();
    private List<Unit> iaUnitRight = new();

    [SerializeField] private GameObject zonePlayerLeft;
    [SerializeField] private GameObject zonePlayerMiddle;
    [SerializeField] private GameObject zonePlayerRight;

    private IEffect leftEffect;
    private IEffect middleEffect;
    private IEffect rightEffect;

    private int unitMax = 6;
    private int unitMaxCol = 8;

    [SerializeField] private List<Line> lines;


    private void Awake()
    {
        if (gridManager != null)
            Destroy(this);
        else gridManager = this;
        grid = GetComponent<Grid>();
        highLight = Instantiate(highLight);
        placementPreview = Instantiate(placementPreview);
    }

    public int AllUnitsPlayer() => playerUnitLeft.Count + playerUnitMiddle.Count + playerUnitRight.Count;
    public int AllUnitsIa() => iaUnitLeft.Count + iaUnitMiddle.Count + iaUnitRight.Count;


    private void Start()
    {
        InputManager.manager.OnSwipeEvent += SelectSquad;
    }

    public int UnitsInCol(Column column, bool isEnemy = false)
    {
        return column switch
        {
            Column.left => isEnemy ? iaUnitLeft.Count : playerUnitLeft.Count,
            Column.middle => isEnemy ? iaUnitMiddle.Count : playerUnitMiddle.Count,
            Column.right => isEnemy ? iaUnitRight.Count : playerUnitRight.Count,
            _ => throw new ArgumentOutOfRangeException(nameof(column), column, null)
        };
    }

    public int AllUnitsInCol(Column column)
    {
        return column switch
        {
            Column.left =>  iaUnitLeft.Count + playerUnitLeft.Count,
            Column.middle => iaUnitMiddle.Count + playerUnitMiddle.Count,
            Column.right => iaUnitRight.Count + playerUnitRight.Count,
            _ => throw new ArgumentOutOfRangeException(nameof(column), column, null)
        };
    }

    public bool? PlayerHaveMore(Column column)
    {
        return column switch
        {
            Column.left => playerUnitLeft.Count == iaUnitLeft.Count ? (bool?)null : playerUnitLeft.Count > iaUnitLeft.Count,
            Column.middle => playerUnitMiddle.Count == iaUnitMiddle.Count ? (bool?)null : playerUnitMiddle.Count > iaUnitMiddle.Count,
            Column.right => playerUnitRight.Count == iaUnitRight.Count ? (bool?)null : playerUnitRight.Count > iaUnitRight.Count,
            _ => throw new ArgumentOutOfRangeException(nameof(column), column, null)
        };
    }

    public float DistancePlayerSquad(Column column)
    {
        var col = column switch
        {
            Column.left => playerUnitLeft,
            Column.middle => playerUnitMiddle,
            Column.right => playerUnitRight,
            _ => playerUnitLeft
        };
        var targetTower = column switch
        {
            Column.left => enemyTower[0],
            Column.middle => enemyTower[1],
            Column.right => enemyTower[2],
            _ => enemyTower[0]
        };
        var max = col.Select(test => Vector3.Distance(test.transform.position, targetTower.transform.position))
            .Prepend(Mathf.Infinity).Min();
        return max;
    }

    public float DistanceAISquad(Column column)
    {
        var col = column switch
        {
            Column.left => iaUnitLeft,
            Column.middle => iaUnitMiddle,
            Column.right => iaUnitRight,
            _ => iaUnitLeft
        };
        var targetTower = column switch
        {
            Column.left => playerTower[0],
            Column.middle => playerTower[1],
            Column.right => playerTower[2],
            _ => playerTower[0]
        };
        var max = col.Select(test => Vector3.Distance(test.transform.position, targetTower.transform.position))
            .Prepend(Mathf.Infinity).Min();
        return max;
    }

    public void DestroyUnit(Unit unit)
    {
        switch (unit.col)
        {
            case Column.left:
                if (unit.isPlayer) playerUnitLeft.Remove(unit);
                else iaUnitLeft.Remove(unit);
                break;
            case Column.middle:
                if (unit.isPlayer) playerUnitMiddle.Remove(unit);
                else iaUnitMiddle.Remove(unit);
                break;
            case Column.right:
                if (unit.isPlayer) playerUnitRight.Remove(unit);
                else iaUnitRight.Remove(unit);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        foreach (var unitSquad in unit.squad)
        {
            unitSquad.squad.Remove(unit);
            unitSquad.ResetTarget();
        }
        CheckPos();
    }

    public void ChangeDrag(bool setTrue)
    {
        isDragingItem = setTrue;
    }

    Vector3Int GetMousePosition()
    {
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(Inputs.manager.touch.screenPosition);
        Vector3Int v = Vector3Int.FloorToInt(worldPoint);
        return grid.WorldToCell(v);
    }

    private void SelectSquad()
    {
        if (isDragingItem || selected) return;
        var current = Inputs.manager.touch.startScreenPosition.x;
        if (current < Screen.width / 3f)
        {
            if (left.Count < 1) return;
            SendSquad(left);
        }
        else if (current < Screen.width * 0.75f)
        {
            if (middle.Count < 1) return;
            SendSquad(middle);
        }
        else if (current > Screen.width * 0.75f)
        {
            if (right.Count < 1) return;
            SendSquad(right);
        }
    }

    private void Update()
    {
        GetMousePosition();
        if (selected && Inputs.manager.touch.phase == TouchPhase.Ended && !playerTileMap.GetTile(GetMousePosition()))
        {
            selected = null;
            ResetPos();
        }
        else if (selected)
        {
            PlacementPreview();
            if (playerTileMap.GetTile(GetMousePosition()))
            {
                highLight.transform.position = new Vector3(GetMousePosition().x, GetMousePosition().y, -2);
                if (Inputs.manager.touch.phase == TouchPhase.Ended) SpawnSelected();
            }
        }

        //   if (cooldown > 0) cooldown -= Time.deltaTime;
        if (Inputs.manager.touch.phase == TouchPhase.Moved) SelectSquad();
    }

    public float TowerPos(bool isPlayer) =>
        isPlayer ? enemyTower[0].transform.position.y : playerTower[0].transform.position.y;

    public void ResetPos()
    {
        placementPreview.transform.position = new Vector3(100, 100, 100);
        highLight.transform.position = new Vector3(100, 100, 100);
    }

    private void PlacementPreview()
    {
        placementPreview.transform.position = Camera.main.ScreenToWorldPoint(InputManager.manager.GetCurrentPos());
        var vector3 = placementPreview.transform.position;
        placementPreview.GetComponent<SpriteRenderer>().sprite = selected.data.visual;
        vector3.z = -1;
        placementPreview.transform.position = vector3;
    }

    public void SendSquad(List<Unit> squad)
    {
        ResetPos();
        if ((isDragingItem || selected) && squad[0].isPlayer) return;
        foreach (var unit in squad)
        {
            unit.squad = new List<Unit>(squad);
            unit.sent = true;
            unit.ResetTarget();
            if (unit.isPlayer) unit.col = squad == left ? Column.left : squad == middle ? Column.middle : Column.right;
            else unit.col = squad == IAleft ? Column.left : squad == IAmiddle ? Column.middle : Column.right;
            switch (unit.col)
            {
                case Column.left:
                    if (unit.isPlayer && playerUnitLeft.Count < unitMax) playerUnitLeft.Add(unit);
                    else if (iaUnitLeft.Count < unitMax) iaUnitLeft.Add(unit);
                    break;
                case Column.middle:
                    if (unit.isPlayer && playerUnitMiddle.Count < unitMax) playerUnitMiddle.Add(unit);
                    else if (iaUnitMiddle.Count < unitMax) iaUnitMiddle.Add(unit);
                    break;
                case Column.right:
                    if (unit.isPlayer && playerUnitRight.Count < unitMax) playerUnitRight.Add(unit);
                    else if (iaUnitRight.Count < unitMax) iaUnitRight.Add(unit);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        squad.Clear();
    }

    public void SpawnSelected()
    {
        if (!selected || !selected.data || isDragingItem) return;
        Spawning(selected.data);
    }


    bool CanBePlacedHere(Vector3 posToCheck, bool _isPlayer)
    {
        var noStuckUnit = false;
        var notLimited = true;
        var col = (posToCheck.x < 0.5f ? Column.left : posToCheck.x is < 0.5f and < 3 ? Column.middle : Column.right);
        if (_isPlayer)
        {
            //noStuckUnit = posToCheck.x < 0.5f ? playerTileMap.GetComponent<PoseCase>().left.Any(x => x.sent) : posToCheck.x is < 0.5f and < 3 ? playerTileMap.GetComponent<PoseCase>().middle.Any(x => x.sent) : playerTileMap.GetComponent<PoseCase>().right.Any(x => x.sent);
            notLimited = posToCheck.x < 0.5f ? playerUnitLeft.Count < unitMax : posToCheck.x is < 0.5f and < 3 ? playerUnitMiddle.Count < unitMax : playerUnitRight.Count < unitMax;
        }
        else
        {
            //noStuckUnit = posToCheck.x < 0.5f ? enemyTileMap.GetComponent<PoseCase>().left.Any(x => x.sent) : posToCheck.x is < 0.5f and < 3 ? enemyTileMap.GetComponent<PoseCase>().middle.Any(x => x.sent) : enemyTileMap.GetComponent<PoseCase>().right.Any(x => x.sent);
            notLimited = posToCheck.x < 0.5f ? iaUnitLeft.Count < unitMax : posToCheck.x is < 0.5f and < 3 ? iaUnitMiddle.Count < unitMax : iaUnitRight.Count < unitMax;
        }
        var correctCase = !(left.Find(x => x.transform.position == posToCheck) ||
                            middle.Find(x => x.transform.position == posToCheck) ||
                            right.Find(x => x.transform.position == posToCheck));
        bool zone = col == Column.left ? zonePlayerLeft.activeSelf :
            col == Column.middle ? zonePlayerMiddle.activeSelf : zonePlayerRight.activeSelf;
        return (correctCase && (!_isPlayer || !zone) || !EffectManager.instance);
    }


    private void CheckPos()
    {
        zonePlayerLeft.SetActive(!(playerUnitLeft.Count < unitMax &&
                                  !playerTileMap.GetComponent<PoseCase>().left.Any(x => x.sent) &&
                                  AllUnitsInCol(Column.left) < unitMaxCol));
        zonePlayerMiddle.SetActive(!(playerUnitMiddle.Count < unitMax &&
                                    !playerTileMap.GetComponent<PoseCase>().middle.Any(x => x.sent) &&
                                    AllUnitsInCol(Column.middle) < unitMaxCol));
        zonePlayerRight.SetActive(!(playerUnitRight.Count < unitMax &&
                                   !playerTileMap.GetComponent<PoseCase>().right.Any(x => x.sent) &&
                                   AllUnitsInCol(Column.right) < unitMaxCol));
    }

    public void Spawning(UnitScriptable unit, bool isPlayer = true, Vector2 position = default)
    {
        if (isPlayer) CheckPos();
        if ((isPlayer && EffectManager.instance && !InkManager.instance.CheckPlayerInk(unit.cost))) //|| cooldown > 0
        {
            selected = null;
            return;
        }
        Vector2 currentPos = isPlayer ? highLight.transform.position : position;
        if (isPlayer && !CanBePlacedHere(currentPos, isPlayer)) return;
        if (isPlayer) isDragingItem = false;
        //cooldown = 0.5f;
        var current = isPlayer
            ? Instantiate(UnitPrefab, highLight.transform.position, Quaternion.identity)
            : Instantiate(UnitPrefab, position, Quaternion.identity);
        current.gameObject.name = unit.name;
        current.data = unit;
        current.isPlayer = isPlayer;
        if (isPlayer) ResetPos();
        switch (currentPos.x)
        {
            case < 0.5f:
                if (current.isPlayer)
                {
                    left.Add(current);
                    if (lines[0].IsPlayerPossession() == true)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[0].lineEffect);
                    }
                }
                else
                {
                    IAleft.Add(current);
                    if (lines[0].IsPlayerPossession() == false)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[0].lineEffect);
                    }
                }

                break;
            case < 3f:
                if (current.isPlayer)
                {
                    middle.Add(current);
                    if (lines[1].IsPlayerPossession() == true)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[1].lineEffect);
                    }
                }
                else
                {
                    IAmiddle.Add(current);
                    if (lines[1].IsPlayerPossession() == false)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[1].lineEffect);
                    }
                }

                break;
            default:
                if (current.isPlayer)
                {
                    right.Add(current);
                    if (lines[2].IsPlayerPossession() == true)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[2].lineEffect);
                    }
                }
                else
                {
                    IAright.Add(current);
                    if (lines[2].IsPlayerPossession() == false)
                    {
                        if (EffectManager.instance)
                            EffectManager.instance.ApplyEffectOnOneUnit(current, isPlayer, lines[2].lineEffect);
                    }
                }

                break;
        }

        if (isPlayer) highLight.transform.position = new Vector3(100, 100, 100);
        if (isPlayer) placementPreview.transform.position = new Vector3(100, 100, 100);
        if (isPlayer) selected = null;
        if (InkManager.instance) InkManager.instance.DecreaseInk(unit.cost, isPlayer);
        inkUi.UpdateInkNumber(InkManager.instance.playerInk);
    }
}