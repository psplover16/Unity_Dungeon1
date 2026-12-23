using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hotkey_FastCtrl_UI : MonoBehaviour
{
    public GameObject inventoryMenu;

    void Update()
    {
        ctrlInventoryMenu();
    }


    // 交易介面快捷鍵控制
    void ctrlInventoryMenu()
    {
        if (inventoryMenu.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                setting.instance.changeInventoryObjStatus();
            }
        }
    }




}
