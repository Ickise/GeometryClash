using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private TMP_Text txt;
    private List<string> headers = new List<string>(){"Summon Units", "Send Units", "Every 40 seconds, a new effect is discovered. To earn it, your units need to be the closest to the enemy wall."};
    private int index = 0;


    private void Start()
    {
        Nexting();
    }

    public void Nexting()
    {
        if(index > headers.Count-1)
        {
            anim.SetTrigger("GoBack");
            index = 0;
        }
        if(index != 0)anim.SetTrigger(index % 2 == 0 ? "Next" : "Next2");
        txt.text = headers[index];
        index++;
    }
}
