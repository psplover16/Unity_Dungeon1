using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public class portal : MonoBehaviour
{
    public float checkplayerDis;
    [Header("表演用，最大亮度")]
    public float maxIntensity;
    [Header("表演用，最大範圍")]
    public float maxScale;

    LayerMask playerLair;
    public float castTime;
    float castTime_now;
    int toCityTime;
    bool prepareToCity;
    void Start()
    {
        playerLair = LayerMask.GetMask("Player");
    }

    // Update is called once per frame
    void Update()
    {
        var playerNear = GameManager.instance.RaycastHit_Bool(transform.position, -transform.up, checkplayerDis, playerLair);
        if (playerNear)
        {
            if (Input.GetKey(KeyCode.P))
            {
                castTime_now -= Time.deltaTime;

                if (castTime_now < 0)
                {
                    // 要設定防呆 只會執行一次
                    toCityTime += 1;
                }
                if (toCityTime < 1)
                {
                    performance();
                }
                if ((toCityTime == 1) && !prepareToCity)
                {
                    prepareToCity = true;
                    StartCoroutine(toCity());
                }
            }
            else
            {
                if (toCityTime < 1)
                {
                    refreshToOriginal(false);
                    GameManager.instance.controllNoticeObj("長按P回城", true);
                }

            }


        }
        else
        {
            if (toCityTime < 1)
            {
                refreshToOriginal();
            }

        }

    }
    // 
    // 
    IEnumerator toCity()
    {
        // playerController_City.instance.cantDo = true;
        charpcterTalk.instance.talking = true;
        // 經由傳送門回去，觸發一些特殊的，需要經過傳送門才會觸發的 function
        // 讓鐵匠對話更新
        City_Special.instance.blacksmith_conversation();
        // 決定攤販是否要登場
        City_Special.instance.ctrlRoleStatus();
        // 刷新攤販販賣的物品
        senseiTrade_All.instance.refreshTradeItem();
        // 更新最高紀錄\
        GameManager.instance.change_MapLV_History();
        // 
        yield return null;
        // 儲存
        SaveManager_MStudio.instance.saveGame();
        yield return null;
        // 
        GameController.instance.toCityScene();
        TransitionManager.instance.transition("dungeon", "city");
        // 
        GameManager.instance.closeNoticeObj();
    }
    // void toCity()
    // {
    //     // playerController_City.instance.cantDo = true;
    //     charpcterTalk.instance.talking = true;
    //     // 經由傳送門回去，觸發一些特殊的，需要經過傳送門才會觸發的 function
    //     City_Special.instance.blacksmith_conversation();
    //     senseiTrade_All.instance.refreshTradeItem();
    //     GameManager.instance.change_MapLV_History();
    //     // 
    //     // 儲存
    //     SaveManager_MStudio.instance.saveGame();
    //     // 
    //     GameController.instance.toCityScene();
    //     TransitionManager.instance.transition("dungeon", "city");
    //     // 
    //     GameManager.instance.closeNoticeObj();
    // }
    void performance()
    {
        GetComponentInChildren<Light2D>().intensity += (maxIntensity - 1) * Time.deltaTime / castTime;
        Vector3 nowScale = GetComponentInChildren<Light2D>().transform.localScale;
        nowScale.x += (maxScale - 1) * Time.deltaTime / castTime;
        nowScale.y += (maxScale - 1) * Time.deltaTime / castTime;
        nowScale.z = 1;
        GetComponentInChildren<Light2D>().transform.localScale = nowScale;
    }




    // 
    void refreshToOriginal(bool NoNeedOpenNotice = true)
    {
        castTime_now = castTime;
        GetComponentInChildren<Light2D>().intensity = 1;
        GetComponentInChildren<Light2D>().transform.localScale = new Vector3(1, 1, 1);
        if (NoNeedOpenNotice)
        {
            GameManager.instance.closeNoticeObj();
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Debug.Log(other.gameObject.name);
        //   Debug.Log(other.OverlapPoint);
    }
    private void OnDrawGizmos()
    {
        // Gizmos.DrawSphere(transform.position, checkplayerDis);
    }
}
