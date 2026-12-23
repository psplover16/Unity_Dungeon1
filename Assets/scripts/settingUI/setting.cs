using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class setting : MonoBehaviour
{
    // public bool pageStatus;
    public static setting instance;
    [Header("settingPage的動畫")]
    public Animator anim;
    [Header("settingPage")]
    public GameObject settingPage;
    [Header("背包")]
    public GameObject InventoryObj;
    [Header("身體裝備")]
    public GameObject playerBag;
    [Header("儲物箱")]
    public GameObject treasureBox;
    [Header("skillTrade")]
    public GameObject skillTrade;
    [Header("senseiTrade")]
    public GameObject senseiTrade;

    [Header("鐵匠打造裝備用的介面")]
    public GameObject blackSmith_UI;
    public chooseBagPage chooseBagPage;
    [Header("UI狀態面板")]
    public GameObject skill_UI;
    [Header("SFX scrollBar UI")]
    public GameObject SFX_scrollBar;
    [Header("BGM scrollBar UI")]

    public GameObject BGM_scrollBar;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        // anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void changePageStatus()
    {
        // pageStatus = !pageStatus;
        settingPage.SetActive(!settingPage.activeSelf);
        SFX_scrollBar.SetActive(false);
        BGM_scrollBar.SetActive(false);
        // anim.SetBool("PageStatus", pageStatus);
    }
    public void changeInventoryObjStatus(string who = null)
    {
        if (charpcterTalk.instance.talking)
        {
            return;
        }
        chooseBagPage.changePage("AllPage");
        playerBag.SetActive(false);
        treasureBox.SetActive(false);
        skillTrade.SetActive(false);
        blackSmith_UI.SetActive(false);
        senseiTrade.SetActive(false);
        switch (who)
        {
            case "treasureBox":
                treasureBox.SetActive(true);
                break;
            case "TradeSkill":
                skillTrade.SetActive(true);
                break;
            case "openPlayerStatus":
                playerBag.SetActive(true);
                Debug.Log(123);
                break;
            case "blackSmith":
                blackSmith_UI.SetActive(true);
                break;
            case "senseiTrade":
                senseiTrade.SetActive(true);
                break;
        }
        if (who == null || who == "")
        {
            charpcterTalk.instance.cantDo = false;
            playerController_City.instance.cantDo = false; //腳色
            InventoryObj.SetActive(false);
        }
        else
        {
            charpcterTalk.instance.cantDo = true;
            playerController_City.instance.cantDo = true;//腳色不能移動
            InventoryObj.SetActive(true);
        }


    }
    public void changeSkill_UI()
    {
        skill_UI.SetActive(!skill_UI.activeSelf);
    }
    // 各page的功能
    public void exitGame()
    {
        Application.Quit();
        // EditorApplication.isPlaying = false;
    }
    public void scrollBarBGM()
    {
        BGM_scrollBar.SetActive(!BGM_scrollBar.activeSelf);
    }
    public void scrollBarSFX()
    {
        SFX_scrollBar.SetActive(!SFX_scrollBar.activeSelf);
    }
}
