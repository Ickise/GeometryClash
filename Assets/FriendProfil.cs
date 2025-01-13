using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendProfil : MonoBehaviour
{
    [SerializeField] private AIProfileData data;
    [SerializeField] private TMP_Text nameIA;
    [SerializeField] private TMP_Text level;
    [SerializeField] private Image img;
    void Start()
    {
        var list = data.possibleNames.Split(" ");
        data.currentName = list[Random.Range(0, ((ICollection)list).Count)];
        data.currentLogo = data.possiblesLogo[Random.Range(0, data.possiblesLogo.Count)];
        nameIA.text = data.currentName;
        img.sprite = data.currentLogo;
        level.text ="LVL" + data.level + "\n" + "R" +data.rank;
    }
    public void Fight()
    {
        if (!DeckManager.Deck || !DeckManager.Deck.CanGo()) return;
        PlayerInfo.instance.currentOpponent = data;
        SceneLoader.loader.LoadScene("new");
    }
}
