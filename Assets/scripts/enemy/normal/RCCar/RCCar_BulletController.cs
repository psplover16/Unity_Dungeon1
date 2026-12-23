using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RCCar_BulletController : MonoBehaviour
{
    // public static RCCar_BulletController instance;
    public Queue<GameObject> RCCar_Bullet_List;

    [Header("生成的子彈")]
    public GameObject bullet;

    [Header("生成位置")]
    public Transform bulletGeneratePos;

    [Header("生成數量")]
    public int bulletGenNum;
    GameObject Player;

    void OnEnable()
    {
        // instance = this;
    }

    private void Start()
    {
        RCCar_Bullet_List = new Queue<GameObject>();
        generateBullet();
        Player = GameObject.Find("Player");
    }

    // 生成子彈
    void generateBullet()
    {
        for (int i = 0; i < bulletGenNum; i++)
        {
            GameObject tempObj = Instantiate(bullet, bulletGeneratePos);
            tempObj.transform.SetParent(transform);
            tempObj.SetActive(false);
            RCCar_Bullet_List.Enqueue(tempObj);
        }
    }

    // 提取子彈
    public void getBullet()
    {
        if (RCCar_Bullet_List.Count <= 1)
        {
            generateBullet();
        }
        GameObject temp = RCCar_Bullet_List.Dequeue();
        temp.transform.position = bulletGeneratePos.position;
        temp.GetComponent<RCCar_Bullet>().playerPos = Player.transform.position;
        temp.SetActive(true);
    }

    public void bulletToList(GameObject obj)
    {   
        obj.SetActive(false);
        RCCar_Bullet_List.Enqueue(obj);
    }
}
