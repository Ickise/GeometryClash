using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NameSetter : MonoBehaviour
{
   [SerializeField] TMP_InputField inputField;

   private void Start()
   {
      SetInfoUI();
   }

   private void SetInfoUI()
   {
      inputField.placeholder.GetComponent<TextMeshProUGUI>().text = $"Change name, current is {PlayerInfo.instance.playerName}";
      inputField.text = "";
   }

   public void SetInfo()
   {
      PlayerInfo.instance.playerName = inputField.text;
      PlayerPrefs.SetString("PlayerName", inputField.text);
      UIManager.manager.SetName();
      SetInfoUI();
   }
}
