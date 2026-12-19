using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class attack : MonoBehaviour
{
    float xVelTest = 0;
    [SerializeField] private GameObject player;
    private PlayerMovement Findz;

    public Boolean attackbegan = false;

    [SerializeField] AudioClip swordSwing;


    AudioSource source; 
    public Boolean CameInContact = false;
    BoxCollider2D attackCollider;

    float playerstartdirY = 0;
    bool hittingvert = false;

    public int attackType;



    
    Animator anim;
    PlayerEnergyControl pec;
    // Start is called before the first frame update
    void Start()
    {
        Findz = FindObjectOfType<PlayerMovement>();
        attackCollider = GetComponent<BoxCollider2D>();
        pec = FindObjectOfType<PlayerEnergyControl>();
        anim = GetComponent<Animator>();

        transform.rotation = Quaternion.Euler(0, 0, 90);

        attackType = 0;
        attackCollider.isTrigger = true;
        anim.speed = 1;

        source = GetComponent<AudioSource>();
    }

    float dashInitialDir;

    // Update is called once per frame

    float dashAttackSpeed = 250f;

    [SerializeField] AudioClip NotToji;

    float initVelPreAttack2 = 0f;
    void Update()
    {

        //Debug.Log(Findz.dirY);


        //Debug.Log(transform.rotation.z);


        if (!attackbegan && Findz.fastRunning )
        {
            initVelPreAttack2 = Findz.rb.velocity.x;
        }

        if(!Findz.fastRunning && !attackbegan)
        {
            initVelPreAttack2 = 0f;
        }

        if (Findz.acd >= 0.2f && Input.GetMouseButtonDown(0) && !attackbegan)
        {
            attackbegan = true;
            attackCollider.enabled = true;
            Findz.acd =0.125f;
            playerstartdirY = Findz.dirY;
            dashAttackSpeed = 250f;


            //added in a ! to the boolean statement

            if(((Findz.justdashed == true) || Findz.justgrappled || Findz.timerPostDashForGenericDashAttack > 0) && !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.W)) {
                Findz.timerPostDashForGenericDashAttack = 0;
                attackType = 2;
                dashInitialDir = Findz.mostrecdirX;

                Findz.grappling = false;
                Findz.grappletimer = 0;
                Findz.fastRunning = false;
                Findz.justdashed = false;

                transform.localPosition = new Vector2( 3 * dashInitialDir,2);
            }
            else
            {
                source.PlayOneShot(swordSwing);
                transform.localPosition = new Vector2(0, 10 * playerstartdirY);
                attackType = 1;
            }

        }

        if(!attackbegan)
        {
            attackCollider.enabled = false;
        }




        if (attackbegan && attackType == 1)
        
        {
            anim.SetInteger("attackNum", 1);

            if (playerstartdirY != 0)
            {
               
                transform.localPosition = new Vector2(0, 3 *playerstartdirY);
                transform.rotation = Quaternion.Euler(0, 0, 90);
                hittingvert = true;



                if(playerstartdirY > 0)
                {
                    transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else
                {
                    transform.localScale = new Vector3(Math.Abs(transform.localScale.x) * - 1, transform.localScale.y, transform.localScale.z);
                }

            }
            else
            {
                transform.localPosition = new Vector2(3 * Findz.mostrecdirX, 0.2f);
                transform.rotation = Quaternion.Euler(0, 0, 0);
                hittingvert = false;

                if (Findz.mostrecdirX > 0)
                {
                    transform.localScale = new Vector3( Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else
                {
                    transform.localScale = new Vector3(Math.Abs(transform.localScale.x) * -1, transform.localScale.y, transform.localScale.z);
                }
            }



        }


        if(attackbegan && attackType == 2)
        {

            transform.rotation = Quaternion.Euler(0, 0, 90);




            transform.localPosition = new Vector2(0, 0);




            anim.SetInteger("attackNum", 2);

            transform.rotation = Quaternion.Euler(0, 0, 0);
            hittingvert = false;


            if (dashInitialDir > 0)
            {
                transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(Math.Abs(transform.localScale.x) * -1, transform.localScale.y, transform.localScale.z);
            }



            Findz.dashing = false;
            Findz.rb.velocity = new Vector2(dashInitialDir * dashAttackSpeed + initVelPreAttack2, Findz.rb.velocity.y);


            xVelTest = Findz.rb.velocity.x;



            dashAttackSpeed+= 850f * Time.deltaTime;

        }


        if (attackbegan && Findz.acd >= 0.125f * 2 &&attackType == 1)
            {
                Findz.acd = 0;

                attackCollider.enabled = false;

                attackbegan = false;

                Findz.dirpushedhorizonhit = 0;
                Findz.dirpushedvertonhit = 0;

                anim.SetInteger("attackNum", 0);

        }


        if (attackbegan && Findz.acd >= 0.125f * 3 && attackType == 2)
        {
            Findz.acd = 0;

            attackCollider.enabled = false;

            attackbegan = false;

            Findz.dirpushedhorizonhit = 0;
            Findz.dirpushedvertonhit = 0;

            anim.SetInteger("attackNum", 0);

        }



        if (!attackbegan)
        {
            Findz.dirpushedhorizonhit = 0;
            anim.SetInteger("attackNum", 0);
            attackCollider.enabled = false;
            enemiesHit.Clear();
            Findz.dirpushedvertonhit = 0;
        }




    }


    List<GameObject> enemiesHit = new List<GameObject>();

    private void OnTriggerEnter2D(Collider2D collision) 
    {

        if(enemiesHit.Contains(collision.gameObject)) return;

        enemiesHit.Add(collision.gameObject);

        if (collision.gameObject.CompareTag("Monster") || collision.gameObject.CompareTag("EnemyAttackNoEnergy"))
        {
            if(collision.gameObject.CompareTag("Monster") && pec.timeScale >= 1)pec.energy += 5f;
            CameInContact = true;

            UniHpManager hpManager = null;
            if (collision.gameObject.CompareTag("Monster")) {
                hpManager = collision.gameObject.GetComponent<UniHpManager>();

                //if (hpManager.timeSinceLastDamage > 0.2f)
                //{

                if (Mathf.Abs(Findz.rb.velocity.x - xVelTest) < 3)
                {
                    Debug.Log("Its working");
                }





                collision.gameObject.GetComponent<UniHpManager>().hp-=Mathf.Clamp(1+ Math.Abs(initVelPreAttack2)/30f,1,999);

                    collision.gameObject.GetComponent<UniHpManager>().tookdamage = true;
                    collision.gameObject.GetComponent<UniHpManager>().timeSinceLastDamage = 0f;
                    //source.PlayOneShot(source.clip);
                //}
            }
            Findz.atkkbdur = 0.2f;

            if (!hittingvert)
            {
                Findz.dirpushedhorizonhit = (int)Mathf.Sign(Findz.gameObject.transform.position.x - collision.gameObject.transform.position.x);
            }
            else
            {
                Findz.dirpushedvertonhit = (int)Mathf.Sign(Findz.gameObject.transform.position.y - collision.gameObject.transform.position.y);

                if (Findz.dirpushedvertonhit > 0) Findz.dashable = true;
            }



            if(attackbegan && attackType == 2)
            {
                Findz.rb.velocity = new Vector2(-50f, dashAttackSpeed/2);
                Findz.acd = 0;

                attackCollider.enabled = false;

                attackbegan = false;

                Findz.dirpushedhorizonhit = 0;
                Findz.dirpushedvertonhit = 0;

                anim.SetInteger("attackNum", 0);
            }

        }



    }


}
