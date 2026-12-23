using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotAni_Func : MonoBehaviour
{
    Animator animator => GetComponent<Animator>();
    robotImpulse _robotImpulse;
    Robot _Robot;    
    moveAttack _moveAttack;
    playerController playercontroll;
    enemy enemyData;

    void Start()
    {
        _robotImpulse = GetComponentInParent<robotImpulse>();
        _Robot = GetComponentInParent<Robot>();
        _moveAttack = GetComponentInParent<moveAttack>();
        playercontroll = GameObject.Find("Player").GetComponent<playerController>();
        enemyData = GetComponentInParent<enemy>();
    }

    // Update is called once per frame
    void Update()
    {

    }



    void DestroyObj()
    {
        enemyData.getChest(true);
        Destroy(transform.parent.parent.gameObject);
    }
    // 
    void tornadoAniStatus(int status)
    {
        _Robot.tornadoStatus = status;
    }

    void ImpulsePrepareOK()
    {
        animator.SetBool("Impulse", true);
        animator.SetFloat("whichAction", 1);
        _robotImpulse.Impulse = true;
    }

    void ImpulseDone()
    {
        _robotImpulse.Impulse = false;
        _robotImpulse.willToIdle = true;
    }


    // 更換動畫動作 (blendTree)
    void changeAnimatorBlendTreeAct(int i)
    {
        animator.SetFloat("whichAction", i);
    }


    void budyGunAttackFin()
    {
        animator.SetBool("bodyGun", false);
        animator.SetFloat("whichAction", 0);
    }


    void shotbodyGunAttack()
    {
        robotWeaveController.instance.getWeave(
        Robot.instance.RobotFaceDir,
        GetComponentInParent<bodyGunAttack>().weaveSpeed * enemyData.monsterSpeed,
        GetComponentInParent<bodyGunAttack>().weaveAcceleration
    );
    }

    void shothandGunAttack()
    {
        RobotBulletController.instance.getBullet(
       Robot.instance.RobotFaceDir,
       GetComponentInParent<handGunAttack>().bulletSpeed * enemyData.monsterSpeed
   );
    }






    private void OnCollisionEnter2D(Collision2D other)
    {
        {
            if (_moveAttack.isMoveAttack)
            {
                if (other.gameObject.CompareTag("Player") || other.gameObject.name == "PlayerHead")
                {
                    playercontroll.HP -= enemyData.basicDamage * _moveAttack.multipleDamage;
                }
            }
        }
    }

}
