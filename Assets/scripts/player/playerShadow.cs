using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerShadow : MonoBehaviour
{
    [Header("影子持續時間")]
    public float shadowTime;
    float shadowTime_now;

    GameObject Player;
    SpriteRenderer playerSprite;


    private void OnEnable()
    {
        Player = GameObject.Find("Player");
        playerSprite = Player.GetComponent<SpriteRenderer>();

        shadowTime_now = shadowTime;
        GetComponent<SpriteRenderer>().sprite = playerSprite.sprite;
       
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        shadowTime_now -= Time.deltaTime;
        if (shadowTime_now <= 0)
        {
            // 關閉
            playerShadowController.instance.PlayerShadowToList(gameObject);
        }
    }
}
