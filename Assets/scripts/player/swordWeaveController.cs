using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swordWeaveController : MonoBehaviour
{
    public static swordWeaveController instance;
    public GameObject weave; //衝擊波
    public Queue<GameObject> weaveList; //衝擊波序列
    public int basicNum; //一次新增幾個?

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        weaveList = new Queue<GameObject>();
        addWeaveToList();
    }

    // void Update()
    // {

    // }
    // 新增衝擊波至列表
    void addWeaveToList()
    {
        for (int i = 0; i < basicNum; i++)
        {
            GameObject temp = Instantiate(weave);
            temp.transform.SetParent(transform);
            temp.SetActive(false);
            weaveList.Enqueue(temp);
        }
    }
    // 取得最舊衝擊波，顯示
    public void getOldWeave()
    {

        GameObject temp = weaveList.Dequeue();
        temp.SetActive(true);
        if (weaveList.Count == 0)
        {
            addWeaveToList();
        }
    }

    public void WeaveBackToList(GameObject obj)
    {
        obj.SetActive(false);
        weaveList.Enqueue(obj);
    }
}
