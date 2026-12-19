using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerHexProj : MonoBehaviour
{
    // Start is called before the first frame update

    
    Rigidbody2D rb;
    BoxCollider2D coll;

    float startVel = 30f;
    public float initXDir = 1f;
    public float initYDir = 1f;
    public float speed = 70f;

    PlayerEnergyControl pec;


    public float finalXDir = 0f;
    public float finalYDir = 0f;
    public float damageNum = 0f;
    float transformScale = 0.1f;

    public bool startFiring = false;

    bool firstFrame = false;
    Vector2 initPos;


    public bool dead = false;
    void Start()
    {
        startFiring = false;
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        rb.velocity = new Vector2(speed, 0f);
        pec = FindObjectOfType<PlayerEnergyControl>();
        firstFrame = true;

        initPos = rb.position;
        ringCenter = new Vector2(initPos.x, initPos.y);
        aliveTimer = 0f;
    }


    float aliveTimer = 0f;

    // Update is called once per frame


    Vector2 ringCenter;
    float theta = 0f;
    void Update()
    {



        if(aliveTimer > 5f)
        {
            Destroy(this.gameObject);
        }
        transform.Rotate(0f, 0f, 360f * Time.deltaTime * pec.timeScale);


        transformScale+= 20f * Time.deltaTime;

        transformScale = Mathf.Clamp(transformScale, 0.1f, 5f);
        transform.localScale = new Vector3(transformScale, transformScale, 1f);

        theta = Mathf.Atan2(-(initPos.y - rb.position.y) ,- (initPos.x - rb.position.x));
        if (!startFiring)
        {

            rb.velocity = new Vector2(initXDir, initYDir) * speed + 2 * pec.timeScale * Mathf.Abs((initPos-rb.position).magnitude )* ( Vector2.right * -Mathf.Sin(theta) + Vector2.up * Mathf.Cos(theta));
            speed -= 100f * Time.deltaTime;

            speed = Mathf.Clamp(speed, 0f, float.MaxValue);
        }
        else
        {
            aliveTimer += Time.deltaTime * pec.timeScale;

            if (firstFrame)
            {
                firstFrame = false;
                speed = 0;
            }
                if(dead == true)
                {
                    finalXDir = 0f;
                    finalYDir = -1f;
                }






            speed += 100f * Time.deltaTime * pec.timeScale;

            speed = Mathf.Clamp(speed, 0f, 1000f);


            ringCenter += speed *pec.timeScale * new Vector2(finalXDir, finalYDir) * Time.deltaTime;





            theta = Mathf.Atan2(-(ringCenter.y - rb.position.y), -(ringCenter.x - rb.position.x));



            rb.velocity = new Vector2(finalXDir, finalYDir) * speed * pec.timeScale + pec.timeScale * Mathf.Abs((ringCenter - rb.position).magnitude) * (Vector2.right * -Mathf.Sin(theta) + Vector2.up * Mathf.Cos(theta));





        }
    }
    List<GameObject> enemiesHit = new List<GameObject>();
    private void OnTriggerEnter2D(Collider2D collision)
    {
        UniHpManager hpManager = null;
        if (enemiesHit.Contains(collision.gameObject)) return;

        enemiesHit.Add(collision.gameObject);

        if (collision.gameObject.CompareTag("Monster") || collision.gameObject.CompareTag("EnemyAttackNoEnergy"))
        {
           

            if (collision.gameObject.CompareTag("Monster"))
            {
                hpManager = collision.gameObject.GetComponent<UniHpManager>();
                collision.gameObject.GetComponent<UniHpManager>().hp -= 0.05f + damageNum;
                collision.gameObject.GetComponent<UniHpManager>().tookdamage = true;
                collision.gameObject.GetComponent<UniHpManager>().timeSinceLastDamage = 0f;
                Destroy(this.gameObject);

            }
           

        }

        if(collision.CompareTag("Wall") && startFiring)
        {
            Destroy(this.gameObject);
        }

        if (collision.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }


    }

}
