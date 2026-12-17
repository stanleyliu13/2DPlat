using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SandyDisappScript : MonoBehaviour
{
    // Start is called before the first frame update


    float timeDur = 0f;
    PlayerEnergyControl pec;
    SpriteRenderer sprite;
    float totalTimeLeft = 0f;
    bool firstFrame = true;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        pec = FindObjectOfType<PlayerEnergyControl>();
        timeDur = 0f;

    }

    

    // Update is called once per frame
    void Update()
    {


        if(pec.timeScale == 1)
        {
            if (firstFrame)
            {

                

                totalTimeLeft =(pec.totalTimeSlowed - timeDur) / Mathf.Sqrt(pec.totalTimeSlowed) / 10f;

                firstFrame = false;
            }

            totalTimeLeft -= Time.deltaTime;

            if(totalTimeLeft <= 0)
            {
                Destroy(this.gameObject);
            }
        }
        else
        {
            timeDur += Time.deltaTime;
            firstFrame = true;
        }

        /*
        float aVal = sprite.color.a;
        Color currSpriteCol = sprite.color;

        sprite.color = new Color(currSpriteCol.r,currSpriteCol.g,currSpriteCol.b, aVal - Time.deltaTime/2);

        */


                
    }

    float power(float baseNum, float exponent)
    {
        float result = 1f;
        for (int i = 0; i < exponent; i++)
        {
            result *= baseNum;
        }
        return result;
    }
}
