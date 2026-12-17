using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerEnergyControl : MonoBehaviour
{
    // Start is called before the first frame update

    public float maxenergy;
    public float energy = 0f;

    float healenergamt = 27f;

    public bool healing = false;
    private float healrate = 27f;
    private bool firsthealdone = false;
    PlayerMovement findz;
    dcoll php;

    [SerializeField] AudioClip timeSlowEnter;
    [SerializeField] AudioClip timeSlowExit;


    Rigidbody2D rb;

    AudioSource source;
    public float superJumpTimer = 1f;
    float dirFacingAfterPressed = 0f;
    public bool abilityMoving = false;

    
    [SerializeField] GameObject throwGrapple;
    [SerializeField] GameObject playerHexProj;
        
    public bool playerOrbSummoning = false;
    float orbSummonCd = 0.25f;


    public float timeScale = 1f;
    int numTimesDashed = 0;
    void Start()
    {
        source = GetComponent<AudioSource>();
        timeScale = 1f;

        maxenergy = 100f;
        timeResumingTimer = 0.4f;
        timeSlowed = false;

        php = FindObjectOfType<dcoll>();    
        findz = FindObjectOfType<PlayerMovement>(); 

        energy = maxenergy;

        rb = findz.GetComponent<Rigidbody2D>();
        initscale = rb.gravityScale;

        timeScaleVal = 0.01f;

    }


    public float totalTimeSlowed = 0f;

    bool timeSlowed = false;

    float timeResumingTimer = 0.4f;
    public float timeScaleVal = 0.01f;

    // Update is called once per frame


    float initscale = 0f;

    Boolean tripletFinished = false;

    int numRingsSummoned = 0;
    List<GameObject> summonedHexOrbs = new List<GameObject>();
    void Update()
    {
        playerOrbSummoning = false;

        if (healing)
        {
            rb.gravityScale = 0;
        }
        else
        {
            rb.gravityScale = initscale;
        }
        if (energy > maxenergy) energy = maxenergy;

        if (energy <= 0f) energy = 0f;

        healrate = 54f;



        if (Input.GetKeyDown(KeyCode.R) && !healing && energy > healenergamt)
        {
            healing = true;
        }


        
        if (Input.GetKeyDown(KeyCode.Q) && !healing && energy >= 33f && !Input.GetKey(KeyCode.W))
        {
            Instantiate(throwGrapple, findz.transform.position, Quaternion.identity);
            
            //energy -= 33f;
        }

        hexOrbFunc();



        if (Input.GetKeyUp(KeyCode.Q) && superJumpTimer <= 0)
        {
            abilityMoving = false;
            playerOrbSummoning = false;
        }




        if (healing)
        {

            findz.rb.velocity = new Vector2(0, 0);
            healenergamt -= Time.deltaTime * healrate;
            energy -= Time.deltaTime * healrate;




            if (healenergamt <= 0f)
            {
                firsthealdone = true;
                php.hp++;

                if (firsthealdone)
                {
                    healrate = 80f;
                    healenergamt = 27f;
                }

                if (php.hp == 5f || energy < healenergamt)
                {
                    Debug.Log("healed");
                    healrate = 27f;
                    healenergamt = 27f;
                    healing = false;
                }


            }

            //abilityMoving = true;

            //rb.gravityScale = 0f;



        }

        


        if ((Input.GetKeyUp(KeyCode.R) || findz.beinghit) && healing)
        {
            healing = false;

            abilityMoving = false;
            firsthealdone = false;
            healrate = 54f;
            healenergamt = 27f;
        }



        if(Input.GetKeyDown(KeyCode.T) && !timeSlowed && energy > 0)
        {
            totalTimeSlowed = 0f;
            source.PlayOneShot(timeSlowEnter);
            timeSlowed = true;
        }else

        if (Input.GetKeyDown(KeyCode.T) && timeSlowed)
        {
            source.PlayOneShot(timeSlowExit);
            timeResumingTimer = 0f;
            timeSlowed = false;
            //rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y);
        }




        
        if(timeSlowed)
        {
            //energy -= 20f * Time.deltaTime;
            energy -= (8f + totalTimeSlowed  * 2) * Time.deltaTime;

            if (energy <= 0f)
            {
                energy = 0f;
                timeSlowed = false;
                source.PlayOneShot(timeSlowExit);
                timeResumingTimer = 0f;
            }

            float t = totalTimeSlowed / 0.4f;
            float currentValue = Mathf.Lerp(1, timeScaleVal, t);

            timeScale = currentValue;   
            totalTimeSlowed += Time.deltaTime;

        }
        else if(timeScale <1f)
        {
            timeResumingTimer += Time.deltaTime;
            float t = timeResumingTimer / 0.5f;
            float currentValue = Mathf.Lerp(timeScaleVal,1, t);

            timeScale = currentValue;
        }


        if (Input.GetKeyDown(KeyCode.G) && energy > 20f)
        {


            energy -= 20f;
            findz.MoveBufferTimer = 0.1f;
            numTimesDashed = 1;

            if (superJumpTimer > 0f)
            {
                numTimesDashed++;
            }
            else
            {
                dirFacingAfterPressed = findz.mostrecdirX;
            }

            superJumpTimer = 1f;

            abilityMoving = true;
        }


        if(abilityMoving == true)
        {

            if (superJumpTimer <= 0f && numTimesDashed > 0 )
            {
                abilityMoving = false;
                numTimesDashed = 0;
            }
            else
            {
                rb.velocity = new Vector2(dirFacingAfterPressed * numTimesDashed * 50f * superJumpTimer * superJumpTimer + (float)(500f * superJumpTimer * superJumpTimer) * dirFacingAfterPressed, 0.1f * 250f * superJumpTimer);
            }


            if(playerOrbSummoning)
            {
                rb.velocity = new Vector2(0f,0f);

            }


        }


        superJumpTimer -= Time.deltaTime;


        if(abilityMoving == false)
        {
            numTimesDashed = 0;
            superJumpTimer = 0f;
        }


    }
    void hexOrbFunc()
    {

        if (Input.GetKeyUp(KeyCode.Q) || Input.GetKeyUp(KeyCode.W))
        {
            tripletFinished = false;
            abilityMoving = false;
        }

        if (Input.GetKey(KeyCode.Q) && Input.GetKey(KeyCode.W) && !healing && !tripletFinished)
        {
            abilityMoving = true;
            playerOrbSummoning = true;

            if (orbSummonCd <= 0f)
            {
                float numProjectiles = 20;

                for (int i = 0; i < numProjectiles * (numRingsSummoned + 1); i++)
                {
                    Vector2 playerpos = new Vector2(transform.position.x, transform.position.y);
                    GameObject proje = Instantiate(playerHexProj, playerpos, Quaternion.identity);
                    proje.GetComponent<playerHexProj>().initXDir = Mathf.Cos(i * 2 * Mathf.PI / (numProjectiles * (numRingsSummoned + 1)));
                    proje.GetComponent<playerHexProj>().initYDir = Mathf.Sin(i * 2 * Mathf.PI / (numProjectiles * (numRingsSummoned + 1)));
                    proje.GetComponent<playerHexProj>().startFiring = false;
                    proje.GetComponent<playerHexProj>().speed = 50f * (numRingsSummoned / 1.2f + 1);
                    proje.GetComponent<playerHexProj>().damageNum = numRingsSummoned/2;



                    summonedHexOrbs.Add(proje);
                }

                numRingsSummoned++;

                orbSummonCd = 0.25f * (numRingsSummoned + 1) * (numRingsSummoned + 1);

            }
            else
            {
                orbSummonCd -= Time.deltaTime;
            }

            if (numRingsSummoned == 3 && orbSummonCd < 0.25f * (numRingsSummoned + 1) * (numRingsSummoned + 1) / 1.5f)
            {



                Vector2 direction = new Vector2(0, 0);
                Scene activeScene = SceneManager.GetActiveScene();

                List<GameObject> rootObjects = new List<GameObject>();
                activeScene.GetRootGameObjects(rootObjects);

                float curMinDist = float.MaxValue;
                Vector2 pos = new Vector2(0, 0);


                foreach (GameObject rootObj in rootObjects)
                {
                    //Debug.Log(rootObj.name);
                    if (rootObj.CompareTag("Monster") && rootObj.gameObject.activeInHierarchy)
                    {
                        if (Mathf.Abs((rootObj.transform.position - this.transform.position).magnitude) < curMinDist)
                        {
                            pos = rootObj.transform.position;
                            curMinDist = Mathf.Abs((rootObj.transform.position - this.transform.position).magnitude);
                            Debug.Log(rootObj.gameObject.transform.position);
                            Debug.Log(rootObj.gameObject.transform.name);
                        }
                    }
                }

                direction = (pos - new Vector2(this.transform.position.x, this.transform.position.y)).normalized;





                numRingsSummoned = 0;
                for (int i = 0; i < summonedHexOrbs.Count; i++)
                {
                    if (summonedHexOrbs[i] != null)
                    {
                        summonedHexOrbs[i].GetComponent<playerHexProj>().finalXDir = direction.x;
                        summonedHexOrbs[i].GetComponent<playerHexProj>().finalYDir = direction.y;
                        summonedHexOrbs[i].GetComponent<playerHexProj>().startFiring = true;
                    }



                }







                summonedHexOrbs.Clear();
                playerOrbSummoning = false;
                orbSummonCd = 0f;

                tripletFinished = true;
            }


        }
        else
        {
            numRingsSummoned = 0;


            Vector2 direction = new Vector2(0, 0);
            Scene activeScene = SceneManager.GetActiveScene();

            List<GameObject> rootObjects = new List<GameObject>();
            activeScene.GetRootGameObjects(rootObjects);

            float curMinDist = float.MaxValue;
            Vector2 pos = new Vector2(0, 0);


            foreach (GameObject rootObj in rootObjects)
            {
                //Debug.Log(rootObj.name);
                if (rootObj.CompareTag("Monster") && rootObj.gameObject.activeInHierarchy)
                {
                    if (Mathf.Abs((rootObj.transform.position - this.transform.position).magnitude) < curMinDist)
                    {
                        pos = rootObj.transform.position;
                        curMinDist = Mathf.Abs((rootObj.transform.position - this.transform.position).magnitude);
                        Debug.Log(rootObj.gameObject.transform.position);
                        Debug.Log(rootObj.gameObject.transform.name);
                    }
                }
            }

            direction = (pos - new Vector2(this.transform.position.x, this.transform.position.y)).normalized;





            numRingsSummoned = 0;
            for (int i = 0; i < summonedHexOrbs.Count; i++)
            {
                if (summonedHexOrbs[i] != null)
                {
                    summonedHexOrbs[i].GetComponent<playerHexProj>().finalXDir = direction.x;
                    summonedHexOrbs[i].GetComponent<playerHexProj>().finalYDir = direction.y;
                    summonedHexOrbs[i].GetComponent<playerHexProj>().startFiring = true;
                }
            }


            summonedHexOrbs.Clear();
            playerOrbSummoning = false;
            orbSummonCd = 0f;
        }


        if (findz.beinghit || findz.parrybdur > 0)
        {


            Vector2 direction = new Vector2(0, 0);
            Scene activeScene = SceneManager.GetActiveScene();

            List<GameObject> rootObjects = new List<GameObject>();
            activeScene.GetRootGameObjects(rootObjects);

            float curMinDist = float.MaxValue;
            Vector2 pos = new Vector2(0, 0);


            numRingsSummoned = 0;
            for (int i = 0; i < summonedHexOrbs.Count; i++)
            {
                if (summonedHexOrbs[i] != null)
                {
                    summonedHexOrbs[i].GetComponent<playerHexProj>().dead = true;
                    summonedHexOrbs[i].GetComponent<playerHexProj>().startFiring = true;
                }
            }
            summonedHexOrbs.Clear();

            abilityMoving = false;
            playerOrbSummoning = false;
            tripletFinished = true;
        }

    }
}
