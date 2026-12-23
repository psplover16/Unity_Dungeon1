using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class playerController_City : MonoBehaviour
{
    public static playerController_City instance;
    Rigidbody2D rb;
    Vector2 movement;
    Animator anim;
    public float movespeed; //移動速動
    public playerController.dirction dir; //面相方向
    // public GameObject wallCanGO;
    // public Camera cam;
    bool isRun;
    public bool cantDo;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(GameObject.Find("Presistebt/GameManager").name);
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if (cantDo)
        {
            movement.x = 0;
            movement.y = 0;
            // return;
        }
        isRun = Input.GetKey(KeyCode.LeftShift);

        switchWalkAnim(); //走路動畫靜止動畫切換
        transform.Find("mask").GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
        // var camPos= cam.WorldToScreenPoint(transform.position);
        // wallCanGO.GetComponent<Renderer>().material.SetVector("_playerPos",camPos);
        // transform.Find("mask").GetComponent<SpriteMask>().sprite=GetComponent<SpriteRenderer>().sprite;
    }
    private void FixedUpdate()
    {
        if (cantDo)
        {
            return;
        }
        var sp = movespeed;
        sp = isRun ? sp * 2 : sp;
        rb.MovePosition(rb.position + movement * sp * Time.fixedDeltaTime);
        playerChangeDirction(); //確認方向
    }
    void switchWalkAnim()
    {
        anim.SetFloat("speed", movement.magnitude); //magnitude  返回该向量的长度
    }
    void playerChangeDirction()
    {
        // Input.GetButton("Horizontal") || Input.GetButton("Vertical")
        if (Input.GetButton("Horizontal") || Input.GetButton("Vertical"))
        {
            if (movement.x == 0)
            {
                if (movement.y > 0)
                    dir = playerController.dirction.up;
                else if (movement.y < 0)
                    dir = playerController.dirction.bottom;
            }
            else if (movement.x > 0)
            {
                if (movement.y == 0)
                    dir = playerController.dirction.right;
                else if (movement.y > 0)
                    dir = playerController.dirction.upRight;
                else if (movement.y < 0)
                    dir = playerController.dirction.bottomRight;
            }
            else if (movement.x < 0)
            {
                if (movement.y == 0)
                    dir = playerController.dirction.left;
                else if (movement.y > 0)
                    dir = playerController.dirction.upLeft;
                else if (movement.y < 0)
                    dir = playerController.dirction.bottomLeft;
            }
            anim.SetFloat("dirction", (float)dir);
        }
    }
}
