using UnityEngine;

public class EffectBar : MonoBehaviour
{
   [SerializeField]private Column col;
   private SpriteRenderer sRender;
   
   public bool? IsPlayerPossession()
   {
      return GridManager.gridManager.PlayerHaveMore(col);
   }

   private void Start()
   {
      sRender = GetComponent<SpriteRenderer>();
   }
   

   private void Update()
   {
      bool? possession = GridManager.gridManager.PlayerHaveMore(col);
      
      if (possession == null)
      {
         sRender.color = Color.gray;
      }
      else
      {
         sRender.color = (bool)possession ? Color.blue : Color.red;
      }
   }
}
