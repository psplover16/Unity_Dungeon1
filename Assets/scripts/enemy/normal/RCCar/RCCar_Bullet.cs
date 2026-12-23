using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RCCar_Bullet : MonoBehaviour
{
    [Header("旋轉速度")]
    public float turn_Sp;

    [Header("移動速度")]
    public float move_Sp;

    [Header("子彈圖")]
    public Transform bulletOBJ;

    //    玩家位置
    [Header("子彈開啟時，玩家當下位置")]
    public Vector3 playerPos;
    Vector3 VecSpeed;
    float monsterSp;
    playerController playercontroll;
    private void OnEnable()
    {
        monsterSp = GetComponentInParent<enemy>().monsterSpeed;
        turn_Sp = 0;
        bulletOBJ.rotation = Quaternion.Euler(0, 0, 0);
        // 子彈移動，朝玩家位置移動


        VecSpeed = (playerPos - transform.position).normalized;
        GetComponent<Rigidbody2D>().velocity = new Vector3(VecSpeed.x, VecSpeed.y, 0) * move_Sp * monsterSp;
    }

    void Start()
    {
        playercontroll = GameObject.Find("Player").GetComponent<playerController>();
    }

    void Update()
    {
        // 子彈旋轉，越轉越快
        turn_Sp += Time.deltaTime;
        // 圖片旋轉角度
        bulletOBJ.rotation = Quaternion.Euler(0, 0, 360f * turn_Sp);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("wall") || other.gameObject.name == "doorClose")
        {
            GetComponentInParent<RCCar_BulletController>().bulletToList(gameObject);
        }
        if (other.CompareTag("Player") || other.name == "PlayerHead")
        {
            playercontroll.HP -= GetComponentInParent<enemy>().basicDamage;
            GetComponentInParent<RCCar_BulletController>().bulletToList(gameObject);

        }

    }
}
