using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fallen_Func : MonoBehaviour
{
    public Fallen _Fallen;
    AnimatorStateInfo animatorInfo => _Fallen.anim.GetCurrentAnimatorStateInfo(0);

    // Animator anim;

    // public GameObject FallenObj;


    private void Start()
    {
        // anim = transform.Find("PIC").GetComponent<Animator>();
    }

    public void deathbomb()
    {
        bool tempp = Physics2D.OverlapCircle(
            transform.position,
            GetComponent<BoxCollider2D>().size.x / 2,
            LayerMask.GetMask("Player") | LayerMask.GetMask("PlayerSneak")
        // |	布林值邏輯    
        );

        if (!_Fallen.isBumb & tempp)
        {
            GameObject.Find("Player").GetComponent<playerController>().HP -= GetComponentInParent<enemy>().basicDamage;
            _Fallen.isBumb = true;
        }

        if ((animatorInfo.normalizedTime > 1.0f) && (animatorInfo.IsName("death"))) //normalizedTime: 範圍0 -- 1,  0是動作開始，1是動作結束
        {
            Destroy(transform.parent.parent.gameObject);
        }
    }
}
