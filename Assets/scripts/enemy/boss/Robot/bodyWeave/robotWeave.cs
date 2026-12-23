using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotWeave : MonoBehaviour
{
    public float dir; //往哪個方向，正表示往東
    public float speed;//基礎速度
    public float acceleration;//加速度

    Vector3 playerPos;
    Vector3 VecSpeed;
    playerController playercontroll;
    [Header("與機器人基礎傷害的倍率差")]
    public float multipleDamage;
    private void Start()
    {
        playercontroll = GameObject.Find("Player").GetComponent<playerController>();
    }
    private void OnEnable()
    {
        // 設定速度
        playerPos = Robot.instance.playerTrans.GetComponent<BoxCollider2D>().bounds.center;
        VecSpeed = (playerPos - transform.position).normalized;
        GetComponent<Rigidbody2D>().velocity = new Vector3(VecSpeed.x, VecSpeed.y, 0) * speed;
        // 角度

        Vector3 tempCalEnler;
        tempCalEnler = playerPos - transform.position;
        float tempAngle = Vector3.Angle(Vector3.right, tempCalEnler);




        // .Find("pic")

        if (dir > 0)
        {
            // GetComponent<SpriteRenderer>().flipX = false;
            transform.localScale = new Vector3(1, 2, 1);
            if (Robot.instance.playerTrans.position.y < transform.position.y)
            {

                tempAngle = -tempAngle;
            }
            transform.rotation = Quaternion.Euler(0, 0, tempAngle);
        }
        else
        {
            transform.localScale = new Vector3(-1, 2, 1);
            if (Robot.instance.playerTrans.position.y > transform.position.y)
            {

                tempAngle = 360 - tempAngle;
            }
            transform.rotation = Quaternion.Euler(0, 0, 180 - tempAngle);
        }
    }
    private void FixedUpdate()
    {
        float aa = GetComponent<Rigidbody2D>().velocity.x;
        GetComponent<Rigidbody2D>().velocity *= 1 + (acceleration) * Time.fixedDeltaTime;
    }




    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("wall") || other.gameObject.name == "doorClose")
        {
            robotWeaveController.instance.weaveToList(gameObject);
        }
        if (other.CompareTag("Player") || other.name == "PlayerHead")
        {
            playercontroll.HP -= GetComponentInParent<enemy>().basicDamage * multipleDamage;
            robotWeaveController.instance.weaveToList(gameObject);
        }
    }



















}
