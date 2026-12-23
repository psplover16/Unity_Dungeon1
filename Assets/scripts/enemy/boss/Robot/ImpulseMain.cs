using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public class ImpulseMain : MonoBehaviour
{
    GameObject player;
    playerController playercontroll;
    public float multipleDamage;
    private void OnEnable()
    {
        GetComponent<Light2D>().enabled = false;
        transform.localScale = new Vector3(1, 1, 1);

    }
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playercontroll = player.GetComponent<playerController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(GetComponent<Light2D>().shapePath);
    }

    // private void OnTriggerExit2D(Collider2D other)
    // {
    //     if (other.CompareTag("wall"))
    //     {
    //         GetComponent<SpriteRenderer>().size = new Vector2(0.01f, 1);
    //         GetComponent<BoxCollider2D>().size = new Vector2(0.01f, 0.925f);
    //         GetComponent<BoxCollider2D>().offset = new Vector2(0.005f, 0);
    //         transform.localPosition = new Vector3(1, 0.022f, 0);
    //         gameObject.SetActive(false);
    //         // willToIdle = true;
    //     }
    // }

    // private void OnTriggerEnter2D(Collider2D other) {
    //     if (other.gameObject.name=="Player")
    //     {
    //          Debug.Log("Enter");
    //     }

    // }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //     if (other.gameObject.name == "Player")
        //     {
        // GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, sneak_alpha);
        //     }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            // Debug.Log("Stay");
            playercontroll.HP -= GetComponentInParent<enemy>().basicDamage * multipleDamage * Time.deltaTime;
        }
    }
}
