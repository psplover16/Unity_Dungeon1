using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotRecoverState : MonoBehaviour
{
    [Header("恢復生命狀態持續時間")]
    public float recoverDuration_Basic;
    float recoverDuration_Now;
    // 
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed;
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;
    Robot RobotData => GetComponent<Robot>();
    public ParticleSystem recoverVFX;

    float basicHP;

    private void FixedUpdate()
    {
        // Debug.Log(HP);
    }

    private void Start()
    {
        basicHP = GetComponentInParent<enemy>().basicHP;
    }

    public IEnumerator recoveAct()
    {
        // 重製 recoverDuration_Now狀態
        recoverDuration_Now = 0;
        // 持續時間越短，代表補的越快
        // 跑到中間
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        animator.SetBool("move", true);
        while (transform.position != tempEnemyPos)
        {
            Robot.instance.MoveSpeed_Now += MoveSpeed_increased * Time.deltaTime;
            transform.position = Vector3.MoveTowards(
                transform.position,
                tempEnemyPos,
                Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
            );
            RobotData.changeDirction();
            yield return null;
        }
        RobotData.facePlayer();
        animator.SetBool("move", false);
        yield return new WaitForSeconds(1 / monsterSp);
        // 在持續時間內回覆100%生命，在固定秒數內補到滿
        // 開啟回復,在持續時間結束或補到血滿
        animator.SetBool("tornado", true);
        recoverVFX.gameObject.SetActive(true);
        recoverVFX.GetComponent<Renderer>().sortingLayerName="Door";
     
        recoverVFX.GetComponent<Renderer>().sortingOrder = 1; 
        // 先看血量
        // 在看秒數
        while ((recoverDuration_Now <= (recoverDuration_Basic / monsterSp)) && (GetComponentInParent<enemy>().HP != basicHP))
        {
            AnimatorStateInfo animatorInfo;
            animatorInfo = animator.GetCurrentAnimatorStateInfo(0); //目前狀態資訊 
            if ((Robot.instance.tornadoStatus == 1) && (animatorInfo.IsName("tornado")))
            {
                GetComponentInParent<enemy>().HP += (basicHP / (recoverDuration_Basic / monsterSp)) * Time.deltaTime;
                recoverDuration_Now += Time.deltaTime;
                if (GetComponentInParent<enemy>().HP > basicHP)
                {
                    GetComponentInParent<enemy>().HP = basicHP;
                }
            }
            yield return null;
        }
        recoverVFX.gameObject.SetActive(false);
        animator.SetBool("tornado", false);
        RobotData.changeState((Robot.State)(0));

        yield return null;
    }
}
