using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotWeaveController : MonoBehaviour
{


 public static robotWeaveController instance;
    public GameObject weave;
    public Queue<GameObject> weaveList;

    [Header("一次生成數量")]
    public int weaveCount;

    private void Awake()
    {
        instance = this;
    }

    public GameObject weaveGroup;

    void Start()
    {
        weaveList = new Queue<GameObject>();
        addweave();
    }

    void addweave()
    {
        for (int i = 0; i < weaveCount; i++)
        {
            var temp = Instantiate(weave);
            temp.transform.SetParent(weaveGroup.transform);
            weaveToList(temp);
        }
    }

    public GameObject getWeave(float weaveDir, float weaveSpeed,float acceleration)
    {
        if (weaveList.Count == 0)
        {
            addweave();
        }
        var temp = weaveList.Dequeue();

        temp.GetComponent<robotWeave>().dir = weaveDir;
        temp.GetComponent<robotWeave>().speed = weaveSpeed;
        temp.GetComponent<robotWeave>().acceleration = acceleration;    

        temp.transform.position = transform.position;
        temp.SetActive(true);
        return temp;
    }

    public void weaveToList(GameObject tt)
    {
        tt.SetActive(false);
        weaveList.Enqueue(tt);
    }


























}
