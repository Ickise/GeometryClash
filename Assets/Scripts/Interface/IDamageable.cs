using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    Vector3 pos();
    bool CheckPlayer(bool currentPlayer);
    bool CheckLine(Column currentCol);
    void TakeDamage(float damage, Vector2 area = new Vector2());

}
