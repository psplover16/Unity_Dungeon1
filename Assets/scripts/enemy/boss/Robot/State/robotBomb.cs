using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotBomb : MonoBehaviour
{
    [Header("爆炸次數")]
    public float explosionTime;
    float explosionTimeNow;
    [Header("幾秒後生成新的爆炸點")]
    public float takebombTime;
    // 
    Animator animator => transform.Find("PIC").GetComponent<Animator>();

    Robot RobotData => GetComponent<Robot>();
    public GameObject explosionObj;

    public Transform bombPos;
    private void OnEnable()
    {

    }

    private void FixedUpdate()
    {
        // Debug.Log(HP);
    }

    private void Start()
    {
        // bombPos = GameObject.Find("VFX").transform;
    }

    public IEnumerator bombAct()
    {



        RobotData.facePlayer();
        animator.SetBool("move", false);
        explosionTimeNow = 0;
        // 先看血量
        // 在看秒數
        while (explosionTimeNow <= explosionTime)
        {
            // 在玩家腳底下生成爆炸物件
            var obj = Instantiate(explosionObj);
            obj.transform.SetParent(bombPos);
            obj.transform.position = Robot.instance.playerTrans.position;
            explosionTimeNow++;
            yield return new WaitForSeconds(takebombTime);

        }

        RobotData.changeState(Robot.State.idle);

    }
}
