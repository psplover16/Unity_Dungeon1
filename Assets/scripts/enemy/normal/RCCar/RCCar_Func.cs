using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RCCar_Func : MonoBehaviour
{
    public GameObject RCCarObj;
    public RCCar _RCCar;
    public RCCar_BulletController bulletScript;
    void Start() { }

    // 轉向動畫優先一切，播完轉彎動畫才繼續行動


    void refreshSpeed()
    {
        //  anim_turnning = false;
        _RCCar.movespeed_now = _RCCar.movespeed;
        _RCCar.anim.SetBool("turn", false);
        _RCCar.anim.SetBool("attackIng", false);
        _RCCar.anim.SetBool("attackStart", false);
        _RCCar.attackStateNow = RCCar.attackState.riseGun;
    }

    void riseGunFinish()
    {
        if (_RCCar.insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.action = RCCar.State.Attack;
            _RCCar.attackStateNow = RCCar.attackState.Attacking;
        }
        else if (_RCCar.insameRoom && !GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.action = RCCar.State.Attack;
            _RCCar.attackStateNow = RCCar.attackState.closeGun;
        }
    }

    void AttackIngFinish()
    {
        if (_RCCar.insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.attackStateNow = RCCar.attackState.Attacking;
        }
        else if (_RCCar.insameRoom && !GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.attackStateNow = RCCar.attackState.closeGun;
        }
    }

    void closeGunFinish()
    {
        if (_RCCar.insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.action = RCCar.State.Attack;
            _RCCar.attackStateNow = RCCar.attackState.Attacking;
        }
        else if (_RCCar.insameRoom && !GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            _RCCar.anim.SetBool("attackIng", false);
            _RCCar.anim.SetBool("attackStart", false);
            _RCCar.attackStateNow = RCCar.attackState.riseGun;
        }
    }
    void shootBullet()
    {
        bulletScript.getBullet();
    }

    // 掛在死亡動畫最後一針
    void DestroyObj()
    {
        GetComponentInParent<enemy>().getChest();
        Destroy(transform.parent.parent.gameObject);
    }
}
