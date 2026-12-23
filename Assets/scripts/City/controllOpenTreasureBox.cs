using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class controllOpenTreasureBox : MonoBehaviour
{
    // public Sprite close, open;
    LayerMask playerLair;
    public float checkDistance;
    public GameObject noticeOpenBox;

    void Start()
    {
        playerLair = LayerMask.GetMask("Player");
    }

    // Update is called once per frame
    void Update()
    {

        var playerNear = GameManager.instance.RaycastHit_Bool(transform.position, -transform.up, checkDistance, playerLair);
        noticeOpenBox.SetActive(playerNear);
        if (playerNear)
        {
            if (Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Space))
            {
                setting.instance.changeInventoryObjStatus("treasureBox");
            }
        }

    }
    // 
    //     private void OnDrawGizmos() {
    //    Gizmos.DrawSphere(transform.position);
    //     }
}
