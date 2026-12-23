using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wallMap : MonoBehaviour
{
    // 掛在牆壁的prefab，當被玩家碰到的時候，把小地圖打開
    void Start()
    {
        // transform.parent.GetChild(0).gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        transform.parent.GetChild(0).gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update() { }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")||other.CompareTag("PlayerNoDamage"))
        {
            transform.parent.GetChild(0).gameObject.SetActive(true);
        }
    }
}
