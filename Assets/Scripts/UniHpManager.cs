using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniHpManager : MonoBehaviour
{
    // Start is called before the first frame update
    public double hp = 5;
    public double maxHP = 0;


    public Boolean tookdamage = false;
    public float timeSinceLastDamage = 0f;

    SpriteRenderer spriteRenderer;

    AudioSource source;
    [SerializeField]AudioClip damageSound;
    PlayerEnergyControl pec;


    bool damagesoundplayed = false;
    void Start()
    {
       
        pec = FindObjectOfType<PlayerEnergyControl>();
        source = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        maxHP = 10;

        timeSinceLastDamage = 1f;
        if(GetComponent<bossmover>() != null)
        {
            maxHP = 70;
        }
        if (GetComponent<wizkingmovement>() != null)
        {
            maxHP = 50;
        }
        if (GetComponent<monkeyman>() != null)
        {
            maxHP = 5;
        }

        if(GetComponent<SwordMasterMovement>()!= null)
        {
            maxHP = 50;
        }


        if (GetComponent<bigManControl>() != null)
        {
            maxHP = 50;
        }

        if(gameObject.name == "Circle")
        {
            maxHP = 50000;
        }

        hp = maxHP;

    }

    // Update is called once per frame
    void Update()


    {

        //source.pitch = pec.timeScale;
        if (hp <= 0)
        {
            Destroy(this.gameObject);
        }

        timeSinceLastDamage += Time.deltaTime;

        if (timeSinceLastDamage > 0f && timeSinceLastDamage < 0.175f)
        {
            if (!damagesoundplayed)
            {
                source.PlayOneShot(damageSound);
                damagesoundplayed = true;
            }
                spriteRenderer.material.color = new Color(255f, 255f, 255f);
        }
        else
        {
            damagesoundplayed = false;  
            spriteRenderer.material.color = new Color(1f, 1f, 1f);
        }

        






    }
}
