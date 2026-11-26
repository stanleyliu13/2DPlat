using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class slidesword : MonoBehaviour
{
    // Start is called before the first frame update


    Rigidbody2D rb;
    BoxCollider2D coll;

    SpriteRenderer sprite;
    public int dirX = 1;
    float speedScale = 1f;

    public float timeTillDeath = 5f;


    public float speed = 50f;

    dcoll playerHP;
    public float accelrate = 150f;

    public float scale = 33f;

    public float scalegrowthrate = 100f;

    PlayerEnergyControl pec;
    float oldtimeScale = 1f;
    void Start()
    {
        pec = FindObjectOfType<PlayerEnergyControl>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        Destroy(gameObject, timeTillDeath);

        playerHP = FindObjectOfType<dcoll>();

        sprite = GetComponent<SpriteRenderer>();
        speedScale = 1f;


        if (dirX == -1)
        {
            sprite.flipX = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(dirX * speed, 0) * speedScale * pec.timeScale;

        speed += accelrate * Time.deltaTime * pec.timeScale;

        //Debug.Log(speed);


        scale += Time.deltaTime * scalegrowthrate * pec.timeScale;
        transform.localScale = new Vector2(scale, scale);

        if (pec.timeScale != oldTimeScale)
        {
            rb.velocity /= oldTimeScale;
            rb.velocity *= pec.timeScale;
        }
        oldTimeScale = pec.timeScale;
    }
    float oldTimeScale = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
    }
}
