using UnityEngine;

public class EffectBar : MonoBehaviour
{
   [SerializeField]private Column col;
   
   public bool? IsPlayerPossession()
   {
      return GridManager.gridManager.PlayerHaveMore(col);
   }
}
