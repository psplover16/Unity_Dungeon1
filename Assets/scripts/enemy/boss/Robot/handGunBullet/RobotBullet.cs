using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotBullet : MonoBehaviour
{
    // 子彈持續到跑出邊界
    // 子彈會一直以X軸方向前進
    // 打到主角子彈消失，並且給傷害
    public float dir; //往哪個方向，正表示往東
    public float speed;
    // public float increasedSpeed; //加速度
    public Sprite[] bulletSprite;
    Vector3 playerPos;
    Vector3 VecSpeed;
    playerController playercontroll;
    [Header("與機器人基礎傷害的倍率差")]
    public float multipleDamage;
    private void OnEnable()
    {
        int i = Random.Range(0, bulletSprite.Length);
        GetComponent<SpriteRenderer>().sprite = bulletSprite[i];

        playerPos = Robot.instance.playerTrans.GetComponent<BoxCollider2D>().bounds.center;
        VecSpeed = (playerPos - transform.position).normalized;
        GetComponent<Rigidbody2D>().velocity = new Vector3(VecSpeed.x, VecSpeed.y, VecSpeed.z) * speed;

        // playerPos = Robot.instance.playerTrans.position.y;
    }

    private void Update() { }
    private void Start()
    {
        playercontroll = GameObject.Find("Player").GetComponent<playerController>();

    }
    private void FixedUpdate()
    {
        // 怪物整體速度在Robot計算好了
        // Vector3 tempPos = new Vector3(dir * 100, playerPosY, 0);
        // playerPos;
        // tempPos.x += dir * speed * Time.fixedDeltaTime;

        //   speed += increasedSpeed * Time.fixedDeltaTime;
        // tempPos
        // playerPos

        // transform.position = Vector3.MoveTowards(
        //     transform.position,
        //     playerPos,
        //     increasedSpeed * Time.fixedDeltaTime
        // );

        // transform.position = tempPos;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("wall"))
        {
            RobotBulletController.instance.bulletToList(gameObject);
        }
        if (other.CompareTag("Player") || other.name == "PlayerHead")
        {
            playercontroll.HP -= GetComponentInParent<enemy>().basicDamage * multipleDamage;
            RobotBulletController.instance.bulletToList(gameObject);
        }
    }
}
