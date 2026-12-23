using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class chooseBagPage : MonoBehaviour
{
    public static chooseBagPage instance;
    public Sprite redRibbon;
    public Sprite blueRibbon;
    public GameObject AllRibbon;
    public GameObject HeadRibbon;
    public GameObject BodyRibbon;
    public GameObject BootRibbon;
    public GameObject WeaponRibbon;
    public GameObject SkillRibbon;
    // 
    public GameObject AllPage;
    // public GameObject HeadPage;
    // public GameObject BodyPage;
    // public GameObject BootPage;
    // public GameObject WeaponPage;
    public GameObject SkillPage;
    [Header("放裝備的節點")]
    public GameObject inventoryNode;
    // [Header("目前在哪個頁面")]
    // public string nowPage;

    private void Awake()
    {
        instance = this;
        // nowPage = "all";
    }
    private void Start()
    {

    }
    // chooseBagPage.instance.changePage(chooseBagPage.instance.nowPage)
    public void changePage(string pageName)
    {
        AllRibbon.GetComponent<Image>().sprite = blueRibbon;
        HeadRibbon.GetComponent<Image>().sprite = blueRibbon;
        BodyRibbon.GetComponent<Image>().sprite = blueRibbon;
        BootRibbon.GetComponent<Image>().sprite = blueRibbon;
        WeaponRibbon.GetComponent<Image>().sprite = blueRibbon;
        SkillRibbon.GetComponent<Image>().sprite = blueRibbon;
        // 

        // 
        // HeadPage.SetActive(false);
        // BodyPage.SetActive(false);
        // BootPage.SetActive(false);
        // WeaponPage.SetActive(false);
        SkillPage.SetActive(false);

        switch (pageName)
        {
            case "AllPage":
                AllRibbon.GetComponent<Image>().sprite = redRibbon;
                GameController.instance.bagPage = "all";
                // changePage_A("all");
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
                senseiTrade_All.instance.controllInventoryBox();
                AllPage.SetActive(true);
                break;
            case "HeadPage":
                HeadRibbon.GetComponent<Image>().sprite = redRibbon;
                GameController.instance.bagPage = "head";
                // changePage_A("head");
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
                senseiTrade_All.instance.controllInventoryBox();
                AllPage.SetActive(true);
                break;
            case "BodyPage":
                BodyRibbon.GetComponent<Image>().sprite = redRibbon;
                GameController.instance.bagPage = "body";
                // changePage_A("body");
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
                senseiTrade_All.instance.controllInventoryBox();
                AllPage.SetActive(true);
                break;
            case "BootPage":
                BootRibbon.GetComponent<Image>().sprite = redRibbon;
                GameController.instance.bagPage = "shoes";
                // changePage_A("shoes");
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
                senseiTrade_All.instance.controllInventoryBox();
                AllPage.SetActive(true);
                break;
            case "WeaponPage":
                WeaponRibbon.GetComponent<Image>().sprite = redRibbon;
                GameController.instance.bagPage = "weapon";
                // changePage_A("weapon");
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
                senseiTrade_All.instance.controllInventoryBox();
                AllPage.SetActive(true);
                break;
            case "SkillPage":
                AllPage.SetActive(false);
                SkillRibbon.GetComponent<Image>().sprite = redRibbon;
                SkillPage.SetActive(true);
                break;
        }
        playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
    }

    void changePage_A(string head)
    {
        for (int i = 0; i < inventoryNode.transform.childCount; i++)
        {
            var tmpObj = inventoryNode.transform.GetChild(i).gameObject;
            if (head == "all")
            {
                tmpObj.SetActive(true);
            }
            else if (tmpObj.name == head)
            {
                tmpObj.SetActive(true);
            }
            else
            {
                tmpObj.SetActive(false);
            }

        }
    }
}
