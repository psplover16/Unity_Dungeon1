using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LifeUIController : MonoBehaviour
{
    public static LifeUIController instance;
    GameObject basicHP_UI;
    GameObject nowHP_UI;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        basicHP_UI = transform.Find("BG").gameObject;
        nowHP_UI = transform.Find("main").gameObject;
    }
    public void lifeUICtrl(float hpNow, float basicHP)
    {
        if (hpNow < 0)
        {
            hpNow = 0;
        }
        nowHP_UI.GetComponent<Image>().fillAmount = ((basicHP - hpNow) / basicHP);
    }
}
