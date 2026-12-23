using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
public class Telport : MonoBehaviour
{
    public string from;
    public string to;
    public TMP_Text input;
    public int count;
    private void Start()
    {
        // bgmManager.instance.changeAudio();
    }
    public void TelportToScene()
    {
        // if(input){
        // GameManager.instance.MapLV=Int32.Parse(input.text) ;
        // }
        if (count != 0)
        {
            return;
        }
        count++;
        StartCoroutine(tt());
    }
    IEnumerator tt()
    {
        SaveManager_MStudio.instance.loadGame();
        yield return null;
        TransitionManager.instance.transition(from, to);
    }
}
