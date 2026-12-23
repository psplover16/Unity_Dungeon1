using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class fadeNotice : MonoBehaviour
{
    [Header("幾秒鐘消逝")]
    public float fadeTime;
    [Header("背景起始多少透明度")]
    public float BasicOpcity_BG;
    public float BasicOpcity_BG_now; //可將該參數刷新，達到延長notice的效果

    public float bg_Color_R;
    public float bg_Color_G;
    public float bg_Color_B;




    [Header("文字起始透明度")]
    public float BasicOpcity_Text;
    public float BasicOpcity_Text_now;

    public float font_Color_R;
    public float font_Color_G;
    public float font_Color_B;
    // 
    [Header("需要消退效果?")]
    public bool noPerformance;



    private void OnEnable()
    {
        BasicOpcity_BG_now = BasicOpcity_BG;
        BasicOpcity_Text_now = BasicOpcity_Text;
        if (GetComponent<Image>())
        {
            GetComponent<Image>().color = new Color(bg_Color_R, bg_Color_G, bg_Color_B, BasicOpcity_BG_now);
        }

        GetComponentInChildren<TMP_Text>().color = new Color(font_Color_R, font_Color_G, font_Color_B, BasicOpcity_Text_now);
    }

    void Start() { }

    // Update is called once per frame
    void Update()
    {
        if (noPerformance)
        {
            return;
        }
        BasicOpcity_BG_now -= BasicOpcity_BG / fadeTime * Time.deltaTime;
        BasicOpcity_Text_now -= BasicOpcity_Text / fadeTime * Time.deltaTime;
        if (GetComponent<Image>())
        {
            GetComponent<Image>().color = new Color(bg_Color_R, bg_Color_G, bg_Color_B, BasicOpcity_BG_now);
        }

        GetComponentInChildren<TMP_Text>().color = new Color(font_Color_R, font_Color_G, font_Color_B, BasicOpcity_Text_now);

        if (BasicOpcity_BG_now <= 0)
        {
            BasicOpcity_BG_now = 0;
            gameObject.SetActive(false);
        }
    }
    private void OnDisable()
    {
        noPerformance = false;
    }
}
