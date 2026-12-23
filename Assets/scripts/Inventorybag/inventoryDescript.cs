using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Threading.Tasks;

public class inventoryDescript
    : MonoBehaviour,
      IPointerEnterHandler,
      IPointerMoveHandler,
      IPointerExitHandler
{
    [Header("放說明的位置")]
    public GameObject descriptObj;


    [Header("物品資料,可以放 身上物品資料/藏寶箱資料/攤販販賣東西的資料")]
    public inventoryBag inventory_ItemData;
    // [Header("儲物箱資料")]
    // public inventoryBag treasureBoxData;
    // [Header("攤販販賣資料")]
    // public inventoryBag senseiTradeData;



    [Header("放語言包-中文")]
    public equipDescript_language inventoryDescriptLangData;

    [Header("生成說明用的物件")]
    public GameObject emptyInventoryDescript;

    List<string> descriptTmp = new List<string>();

    private void Update()
    {
        if (GetComponent<RectTransform>().sizeDelta != transform.GetChild(0).GetComponent<RectTransform>().sizeDelta)
        {
            GetComponent<RectTransform>().sizeDelta = transform.GetChild(0).GetComponent<RectTransform>().sizeDelta;
        }

    }

    public void OnPointerMove(PointerEventData e)
    {
        //   if (e.pointerCurrentRaycast.gameObject.transform.parent.parent == transform)
        //     {
        //         Debug.Log(e.pointerCurrentRaycast.gameObject.transform.parent.name);
        //         Debug.Log(e.pointerCurrentRaycast.gameObject.transform.parent.GetSiblingIndex());
        //         descriptObj.SetActive(true);
        //     }
        // OnPointerEnter
        // OnPointerMove
    }

    public void OnPointerEnter(PointerEventData e)
    {
        StartCoroutine(pointMove_fun(e));
    }

    IEnumerator pointMove_fun(PointerEventData e)
    {
        if (e.pointerCurrentRaycast.gameObject.transform.parent.parent.parent == transform)
        {
            int key = e.pointerCurrentRaycast.gameObject.transform.parent.GetSiblingIndex();
            // inventoryBagData.itemList[key].itemAbility

            // public string KeyName;
            // public float val;
            // var isTreasureBox_Item = e.pointerCurrentRaycast.gameObject.GetComponent<inventoryDrag>().isTreasureBox_Item;
            var detailBagData = inventory_ItemData.itemList[key].itemAbility;
            // isTreasureBox_Item ? treasureBoxData.itemList[key].itemAbility : inventoryBagData.itemList[key].itemAbility;
            // 0715

            // treasureBoxData
            descriptTmp.Clear();
            yield return null;

            for (int i = 0; i < detailBagData.Count; i++)
            {
                // 1.數值為0 不處理
                if (detailBagData[i].val != 0)
                {
                    // 2.翻譯的key 相同的話，直接用，不同的話，重新找

                    if (inventoryDescriptLangData.data[i].KeyName == detailBagData[i].KeyName)
                    {
                        // Debug.Log(inventoryDescriptLangData.data[i].Lang);

                        // 3.若說明的格子大於等於 該裝備實際要說明的 數目，修改內部說明。
                        // 3.若沒有，則添加新格子，直到 說明的格子大於等於 該裝備實際要說明的 數目   
                        descriptTmp.Add(
                            inventoryDescriptLangData.data[i].Lang + " " + detailBagData[i].val
                        );
                    }
                    else
                    {

                    }
                }
            }
            yield return null;
            while (descriptObj.transform.childCount < descriptTmp.Count)
            {
                addEmptyBox();
            }
            yield return null;
            closeAllBox();
            yield return null;
            for (int z = 0; z < descriptTmp.Count; z++)
            {
                descriptObj.transform.GetChild(z).gameObject.SetActive(true);
                descriptObj.transform.GetChild(z).GetComponent<TMP_Text>().text = descriptTmp[z];
            }
            yield return null;
            // 把全部子結點關閉
            descriptObj.SetActive(true);
        }
        yield return null;
    }

    public void OnPointerExit(PointerEventData e)
    {
        // descriptObj.SetActive(false);
    }

    // 生成空的裝備敘述格
    void addEmptyBox()
    {
        var obj = Instantiate(emptyInventoryDescript);
        obj.transform.SetParent(descriptObj.transform);
        obj.transform.localScale = new Vector3(1, 1, 1);
    }

    void closeAllBox()
    {
        List<Transform> lst = new List<Transform>();
        foreach (Transform child in descriptObj.transform)
        {
            lst.Add(child);
        }
        //可以批量操作
        for (int i = 0; i < lst.Count; i++)
        {
            lst[i].gameObject.SetActive(false);
        }
        lst = null;

        // Debug.Log(descriptObj.transform.childCount);
        // for (int i = 0; i < descriptObj.transform.childCount; i++)
        // {
        //     Debug.Log(descriptObj.GetComponentsInChildren<Transform>()[i].gameObject.name);
        //     // descriptObj.GetComponentsInChildren<Transform>()[i].gameObject.SetActive(false);
        // }
    }

    Task aa()
    {
        return Task.Run(
            () =>
            {
                var obj = Instantiate(emptyInventoryDescript);
                obj.transform.SetParent(descriptObj.transform);
            }
        );
        // https://wudaijun.com/2021/11/c-sharp-unity-async-programing/
    }
    private void OnDisable()
    {

        for (int i = 0; i < descriptObj.transform.childCount; i++)
        {
            descriptObj.transform.GetChild(i).gameObject.SetActive(false);
        }
    }
}
