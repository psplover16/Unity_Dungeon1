using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chest : MonoBehaviour
{
    [Header("偵測範圍")]
    public float distance;
    // [Header("生成位置")]
    // public Vector2 dropPos;
    // [Header("生成在哪個房間?")]
    // public GameObject dropRoomPos;
    GameObject player;
    Vector2 objCenter;
    LayerMask playerLayer;
    Animator anim;
    bool player_near;
    GameObject notice;

    private void OnEnable()
    {

    }
    void Start()
    {
        // transform.SetParent(dropRoomPos.transform);
        player = GameObject.Find("Player");
        objCenter = GetComponent<BoxCollider2D>().bounds.center;
        playerLayer = LayerMask.GetMask("Player");
        anim = GetComponent<Animator>();
        notice = transform.Find("notice").gameObject;
    }


    void Update()
    {
        player_near = Physics2D.OverlapCircle(objCenter, distance, playerLayer);
        if (player_near)
        {
            notice.SetActive(true);
            if (Input.GetButtonDown("Submit"))
            {
                anim.SetTrigger("open");
            }

        }
        else
        {
            notice.SetActive(false);
        }
    }


    // 檢查身上是否滿了?? 滿了 箱子關閉。沒滿，東西跑到背包
    void getChest()
    {
        GetComponent<instantiateEquip>().getItem();
    }


    private void OnDrawGizmos()
    {
        // Gizmos.color = Color.yellow;
        // Gizmos.DrawSphere(GetComponent<BoxCollider2D>().bounds.center, distance);
    }
}
