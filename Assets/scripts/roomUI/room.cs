using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class room : MonoBehaviour
{
    public GameObject doorup,
        doordown,
        doorleft,
        doorright;
    public bool roomup,
        roomdown,
        roomleft,
        roomright;
    public int stepToStart; //與起始房間的距離
    public int doorCount;
    public bool bossRoom;
    public bool inThisRoom;
    bool toBossRoomShake;

    void Start()
    {
        doorup.SetActive(roomup);
        doordown.SetActive(roomdown);
        doorleft.SetActive(roomleft);
        doorright.SetActive(roomright);
    }

    public void updatRoom()
    {
        stepToStart = (int)(
            Mathf.Abs(transform.position.x / roomGenerate.instance.Xdistance)
            + Mathf.Abs(transform.position.y / roomGenerate.instance.Ydistance)
        );
        //1. GameObject.Find()：寻找Hierarchy面板中的activie 不为false的游戏对象；
        //2. Transform.Find（）
        // 通过名字获取到一个"子"物体，该方法可以获取到隐藏（inactive）的GameObject,可以通过先获得父对象（active必须为true），再通过寻找孩子Transform.Find（）
        // Find()方法只能直接去找子节点，如果你想找 孙节点，那么可以用”/“符号把层级关系隔开，找起来很方便。同样无论”xxxx”对象是否active = true 都是可以直接找到对象的。

        // 3.transform.GetChild(index)；index为索引，0,1,2,3,4代表第几个child.

        gameObject.transform.Find("Canvas/Text").gameObject.GetComponent<Text>().text =
            stepToStart.ToString();
        if (roomup)
            doorCount++;
        if (roomdown)
            doorCount++;
        if (roomleft)
            doorCount++;
        if (roomright)
            doorCount++;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // if (GetComponentInParent<roomGenerate>().isDone != true)
        // {
        //     return;
        // }
        // 玩家碰到，標記player在房間位置
        if (other.CompareTag("Player") || other.CompareTag("PlayerNoDamage"))
        {
            inThisRoom = true;
            if (!bossRoom)
            {
                // StartCoroutine(cameraController.instance.changeTarget(transform));
                cameraController.instance.changeTarget(transform);
            }
            else
            {
                if (toBossRoomShake)
                {
                    return; //有來過王房就不能再觸發
                }
                StartCoroutine(enterBossRoom());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("PlayerNoDamage"))
        {
            inThisRoom = false;
        }
    }

    IEnumerator enterBossRoom()
    {
        cameraController.instance.changeTarget(transform);
        toBossRoomShake = true;
        // 王房門開關

        doorup.transform.Find("doorClose").gameObject.SetActive(true);
        doorup.transform.Find("doorOpen").gameObject.SetActive(false);

        doordown.transform.Find("doorClose").gameObject.SetActive(true);
        doordown.transform.Find("doorOpen").gameObject.SetActive(false);

        doorleft.transform.Find("doorClose").gameObject.SetActive(true);
        doorleft.transform.Find("doorOpen").gameObject.SetActive(false);

        doorright.transform.Find("doorClose").gameObject.SetActive(true);
        doorright.transform.Find("doorOpen").gameObject.SetActive(false);
        // 上一間房的資料
        room lastTargetRoom = cameraController.instance.lastTarget.GetComponent<room>();

        lastTargetRoom.doorup.transform.Find("doorClose").gameObject.SetActive(true);
        lastTargetRoom.doorup.transform.Find("doorOpen").gameObject.SetActive(false);

        lastTargetRoom.doordown.transform.Find("doorClose").gameObject.SetActive(true);
        lastTargetRoom.doordown.transform.Find("doorOpen").gameObject.SetActive(false);

        lastTargetRoom.doorleft.transform.Find("doorClose").gameObject.SetActive(true);
        lastTargetRoom.doorleft.transform.Find("doorOpen").gameObject.SetActive(false);

        lastTargetRoom.doorright.transform.Find("doorClose").gameObject.SetActive(true);
        lastTargetRoom.doorright.transform.Find("doorOpen").gameObject.SetActive(false);

        // 喚醒王

        // Debug.Log(transform.Find("Robot/main"));
        for (int i = 0; i < GetComponentsInChildren<enemy>().Length; i++)
        {
            GetComponentsInChildren<enemy>()[i].transform.Find("main").gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(0.5f);
        cameraController.instance.shake = 1;
        cameraController.instance.shakeAmount = 0.7f;
    }
}
