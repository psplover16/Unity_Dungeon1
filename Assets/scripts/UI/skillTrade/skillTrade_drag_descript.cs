using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
public class skillTrade_drag_descript :
    MonoBehaviour,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IPointerEnterHandler,
    IPointerMoveHandler,
    IPointerExitHandler
{
    [Header("生成時代進來的參數")]
    public bool sold; //是否售出，售出表示已經得到該技能
    public int skillNum; //表示幾號技能
    public GameObject descriptContentPos; //放置描述技能的地方
    public GameObject moneyPos; //金額修改的地方
    // 
    [Header("雙擊時間")]
    public float minTime;
    public skillData _skillData;
    public skillGetStatus _skillGetStatus;
    // 
    float timeNow;
    Transform originalPos;


    private void OnEnable()
    {
        transform.parent.GetComponent<Image>().sprite = skillTradeManager.instance.emptyBoxSprite;
        transform.parent.GetComponent<Image>().color = skillTradeManager.instance.white;
    }

    private void Update()
    {
        // if (timeNow > 0)
        // {
        //     timeNow -= Time.deltaTime;
        // }
    }

    public void OnPointerClick(PointerEventData e)
    {
        // if (timeNow > 0)
        // {

        // }
        // timeNow = minTime;
        descriptContentPos.GetComponentInParent<TMP_Text>().text = _skillData.AllSkillData[skillNum].descript;
        moneyPos.GetComponentInParent<TMP_Text>().text = _skillData.AllSkillData[skillNum].price.ToString();
        skillTradeManager.instance.refreshSkillChoose(gameObject,skillNum);

    }
    // 

    private void OnDisable()
    {
        descriptContentPos.GetComponentInParent<TMP_Text>().text = "";
        moneyPos.GetComponentInParent<TMP_Text>().text = "";
    }

    // 
    public void OnBeginDrag(PointerEventData e)
    {
        // originalPos = transform.parent;
        // transform.SetParent(skillTradeManager.instance.skillTradeDrag);
        // GetComponent<Image>().raycastTarget = false;
    }

    public void OnDrag(PointerEventData e)
    {
        // transform.position = e.position;
        // skillTradeManager.instance.oobbjj = e.pointerCurrentRaycast.gameObject;
        // Debug.Log(e.pointerCurrentRaycast.gameObject.name);
        // Debug.Log(e.pointerCurrentRaycast.gameObject.transform.parent.name);
    }

    public void OnEndDrag(PointerEventData e)
    {
        // transform.SetParent(originalPos);
    }
    // 
    public void OnPointerEnter(PointerEventData e)
    {
        // descriptContentPos.GetComponentInParent<TMP_Text>().text = _skillData.AllSkillData[skillNum].descript;
        // moneyPos.GetComponentInParent<TMP_Text>().text = _skillData.AllSkillData[skillNum].price.ToString();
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
    public void OnPointerExit(PointerEventData e)
    {
        // descriptObj.SetActive(false);
        // descriptContentPos.GetComponentInParent<TMP_Text>().text = "";
        // moneyPos.GetComponentInParent<TMP_Text>().text = "";

    }

}
