using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerShadowController : MonoBehaviour
{
    public static playerShadowController instance;
    public GameObject playerShadow;
    public Queue<GameObject> playerShadowList;
    [Header("一次生成數量")]
    public int playerShadowCount;


    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        playerShadowList = new Queue<GameObject>();
        addPlayerShadow();
    }
    void Update()
    {

    }

    void addPlayerShadow()
    {
        for (int i = 0; i < playerShadowCount; i++)
        {
            GameObject temp = Instantiate(playerShadow);
            temp.transform.SetParent(transform);
            temp.SetActive(false);
            playerShadowList.Enqueue(temp);
        }
    }
    public void getPlayerShadow(Vector3 t,float alpha)
    {
        GameObject temp = playerShadowList.Dequeue();
        temp.SetActive(true);
         temp.transform.position = t;
        temp.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, alpha);
        if (playerShadowList.Count == 0)
        {
            addPlayerShadow();
        }
    }
    public void PlayerShadowToList(GameObject tt)
    {
        tt.SetActive(false);
        playerShadowList.Enqueue(tt);
    }
}
