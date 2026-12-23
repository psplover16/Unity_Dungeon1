using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swordWeave : MonoBehaviour
{
    public playerController playerData;
    public float damageMinus; //傷害減免
    [Header("觀測用")]
    public int dir;
    public float rotateNum; //旋轉角度

    public bool mirrorY; //是否開啟圖片鏡像
    private void Start()
    {
        playerData = GameObject.Find("Player").GetComponent<playerController>();
    }
    private void OnEnable()
    {

        playerData = GameObject.Find("Player").GetComponent<playerController>();
        damageMinus = playerData.weave_reduce;
        dir = (int)playerData.dir;
        switch (dir)
        {
            case 0:
                rotateNum = 90;

                break;
            case 1:
                rotateNum = 45;

                break;
            case 2:
                rotateNum = 0;

                break;
            case 3:
                rotateNum = -45;

                break;
            case 4:
                rotateNum = -90;


                break;
            case 5:
                rotateNum = -135;

                break;
            case 6:
                rotateNum = -180;

                break;
            case 7:
                rotateNum = -225;

                break;
        }

        rotateNum += Random.Range(-22.5f, 22.5f);
        transform.rotation = Quaternion.Euler(0, 0, rotateNum);
        transform.position = playerData.transform.Find("playerWeapon").position;

        mirrorY = (Random.value > 0.5);
        GetComponent<SpriteRenderer>().flipY = mirrorY;
    }

    void Update()
    {
        weaveMove();
    }


    void weaveMove()
    {
        Vector3 tempLocalPos = transform.localPosition;
        float sqrtPos = Mathf.Sqrt(Mathf.Pow(playerData.weaveSpeed * Time.deltaTime, 2) / 2);
        switch (dir)
        {
            case 0:
                tempLocalPos.y += playerData.weaveSpeed * Time.deltaTime;
                break;
            case 1:
                tempLocalPos.x += sqrtPos;
                tempLocalPos.y += sqrtPos;
                break;
            case 2:
                tempLocalPos.x += playerData.weaveSpeed * Time.deltaTime;
                break;
            case 3:
                tempLocalPos.x += sqrtPos;
                tempLocalPos.y -= sqrtPos;
                break;
            case 4:
                tempLocalPos.y -= playerData.weaveSpeed * Time.deltaTime;
                break;
            case 5:
                tempLocalPos.x -= sqrtPos;
                tempLocalPos.y -= sqrtPos;
                break;
            case 6:
                tempLocalPos.x -= playerData.weaveSpeed * Time.deltaTime;
                break;
            case 7:
                tempLocalPos.x -= sqrtPos;
                tempLocalPos.y += sqrtPos;
                break;
        }
        // Mathf.Sqrt(Mathf.Pow(playerData.weaveSpeed * Time.deltaTime, 2)/2)
        transform.localPosition = tempLocalPos;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Debug.Log(other.gameObject.name);
        if (other.CompareTag("wall") || other.gameObject.name == "doorClose")
        {

            swordWeaveController.instance.WeaveBackToList(gameObject);
        }
        if (other.CompareTag("enemy"))
        {
            other.GetComponentInParent<enemy>().HP -= playerData.attackDamage / damageMinus;
            swordWeaveController.instance.WeaveBackToList(gameObject);
        }
    }
}
