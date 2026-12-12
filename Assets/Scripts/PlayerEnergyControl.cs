using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    [SerializeField] GameObject hollowPurple;
    [SerializeField] GameObject playerOrb;
        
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


        if(Input.GetKey(KeyCode.Q) && Input.GetKey(KeyCode.W) && !healing && energy >= 33f)
        {
            energy -= 2f * Time.deltaTime;
            abilityMoving = true;
            playerOrbSummoning = true;
            if(orbSummonCd <= 0f)
            {
                Vector2 pos = new Vector2(findz.transform.position.x + UnityEngine.Random.Range(-1f, 1f) * 20f, findz.transform.position.y + UnityEngine.Random.Range(-1f, 1f) * 20f); 
                Instantiate(playerOrb, pos, Quaternion.identity);
                orbSummonCd = 0.25f;
            }
            else
            {
                orbSummonCd -= Time.deltaTime;
            }
        }
        else
        {
            playerOrbSummoning = false;
        }


        if(Input.GetKeyUp(KeyCode.Q) && superJumpTimer <= 0)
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


        /*

        if (Input.GetKeyDown(KeyCode.T) && energy >= 1f)
        {
            energy -= 1f;


            Vector2 pos = new Vector2(findz.transform.position.x + 10 * findz.mostrecdirX, findz.transform.position.y); 
            slopsaki purpleScript = Instantiate(hollowPurple, pos, Quaternion.identity).GetComponent<slopsaki>();
            purpleScript.speed = 70f;
            purpleScript.dirX = findz.mostrecdirX;

        }
        */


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
            energy -= 1f * Time.deltaTime;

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
                rb.velocity = new Vector2(- 60f,30f);

            }


        }


        superJumpTimer -= Time.deltaTime;


        if(abilityMoving == false)
        {
            numTimesDashed = 0;
            superJumpTimer = 0f;
        }


    }
}
