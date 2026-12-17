using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class everythingTinter : MonoBehaviour
{
    // Start is called before the first frame update
    SpriteRenderer sprite;
    PlayerMovement findz;
    SpriteRenderer playerSprite;
    PlayerEnergyControl pec;
    void Start()
    {
        pec = FindObjectOfType<PlayerEnergyControl>();
        findz = FindObjectOfType<PlayerMovement>();
        sprite = GetComponent<SpriteRenderer>();
        playerSprite = findz.GetComponent<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        if (pec.timeScale < 1)
        {
            sprite.enabled = true;
        }
        else
        {
            sprite.enabled = false;
        }

    }
}
