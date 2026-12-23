using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{
    public inventoryBag inventory_Bag;
    public bodyEquipBag bodyEquip_Bag;
    public statusValue playerBasic_Status;
    public skillGetStatus skill_GetStatus;
    public cityStatus cityStatuses;
    [Header("目前樓層數")]
    public int MapLV; //目前樓層數

    public static GameManager instance;
    public Vector3 mouseWorldPos => Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
    // public Camera cc;
    private bool canClick;
    public GameObject fadeNoticeObj;
    public List<GameObject> moneyUI;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // DontDestroyOnLoad(instance);
        }
    }
    private void Start()
    {
        TransitionManager.instance.transition(null, "title");
        // startGame();
    }

    public void startGame()
    {
        MapLV = playerBasic_Status.MapLV_Last;
        refreshMoney();
    }

    private void Update()
    {
        // 雙擊觸發"場上"物件，非UI
        // if (SceneManager.GetActiveScene().name != "dungeon")
        // {
        //     // cc = Camera.main;
        //     canClick = ObjectAtMousePos();
        //     if (canClick && Input.GetMouseButtonDown(0))
        //     {
        //         // Debug.Log(ObjectAtMousePos().gameObject.name);
        //         clickAction(ObjectAtMousePos().gameObject);
        //     }
        // }

    }


    // 變更最身歷史紀錄
    public void change_MapLV_History()
    {
        if (MapLV > playerBasic_Status.MapLV_History)
        {
            playerBasic_Status.MapLV_History = MapLV;
        }
        playerBasic_Status.MapLV_Last = MapLV;
    }

    public void refreshMoney()
    {
        foreach (var item in moneyUI)
        {
            item.GetComponent<TMP_Text>().text = playerBasic_Status.money.ToString();
        }
    }

    void clickAction(GameObject clickObj)
    {
        // Debug.Log(clickObj);
        // clickObj.GetComponent<Telport>().TelportToScene(); //0713

        // var trlport = clickObj.GetComponent<Telport>();
        // switch (clickObj.tag)
        // {
        //     case "Telport": //一般換場景
        //         trlport?.TelportToScene();
        //         break;
        //     case "Login": //登入換場景
        //         TMP_InputField accCom = GameObject.Find("Input1").GetComponent<TMP_InputField>();
        //         TMP_InputField pswCom = GameObject.Find("Input2").GetComponent<TMP_InputField>();

        //         // 確認帳號密碼
        //         if (accCom.text == data.instance.account)
        //         {
        //             if (pswCom.text == data.instance.password)
        //             {
        //                 trlport?.TelportToScene();
        //             }
        //         }

        //         break;
        // }
    }

    private Collider2D ObjectAtMousePos()
    {
        return Physics2D.OverlapPoint(mouseWorldPos);
    }
    // 
    public bool RaycastHit_Bool(Vector2 original, Vector2 dir, float length, LayerMask lair)
    {
#if UNITY_EDITOR
        Debug.DrawRay(original, dir * length, Color.red);
#endif
        return Physics2D.Raycast(original, dir, length, lair);
    }

    public bool OverlapCircle_Bool(Vector2 ori, float dis, LayerMask lair)
    {
        var a = Physics2D.OverlapCircle(ori, dis, lair);
        return a;
    }
    public void controllNoticeObj(string t, bool noPref = false)
    {
        fadeNoticeObj.SetActive(true);
        fadeNoticeObj.GetComponentInChildren<TMP_Text>().SetText(t);
        fadeNoticeObj.GetComponent<fadeNotice>().noPerformance = noPref;
    }
    public void closeNoticeObj()
    {
        fadeNoticeObj.SetActive(false);
    }
}

// 回城 要把所有UI關閉
// 4.只要在迷宮死掉，inventoryBag會清空，傳送回城市
// 音效



// 7.新增-回城術
// 在迷宮中，一間房間怪物數量 與 地圖等級有關 
// 持續 按下P，    N秒後傳送回城市
// 新增-有裝備 可以減少回城施法時間
// 回城術有CD，很長，一開始處於冷卻狀態  

