using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class robotBombPoint : MonoBehaviour
{
    GameObject explosionVFX;

    [Header("幾秒後爆炸")]
    public float bombTime;
    ParticleSystem[] particleSystems;
    playerController playercontroll;

    [Header("與機器人基礎傷害的倍率差")]
    public float multipleDamage;
    void Start()
    {
        explosionVFX = transform.Find("BigExplosion").gameObject;
        playercontroll = GameObject.Find("Player").GetComponent<playerController>();
        particleSystems = transform.Find("BigExplosion").GetComponentsInChildren<ParticleSystem>();

    }

    // Update is called once per frame
    void Update()
    {
        if (explosionVFX.activeSelf)
        {
            bool destroyOBJ = true;
            foreach (ParticleSystem ps in particleSystems)
            {


                if (!ps.isStopped)
                {
                    destroyOBJ = false;
                }
            }


            if (destroyOBJ)
            {
                Destroy(gameObject);
            }
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playercontroll.HP -= GetComponentInParent<enemy>().basicDamage * multipleDamage;
        }
    }

}
