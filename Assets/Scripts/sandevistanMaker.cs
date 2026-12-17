using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class sandevistanMaker : MonoBehaviour
{
    [SerializeField] GameObject sandevistanPrefab;
    PlayerEnergyControl pec;
    // Start is called before the first frame update
    SpriteRenderer sprite;
    Gradient loopGradient;

    PlayerMovement findz;
    float cd = 0.03f;
    void Start()
    {
        findz = FindObjectOfType<PlayerMovement>();
        loopGradient = new Gradient();
        sprite = GetComponent<SpriteRenderer>();
        timer = 0f;
        pec = GetComponent<PlayerEnergyControl>();


    }

    float timer = 0f;
    float hue = 0f;
    // Update is called once per frame

    float timeAfterDeath = 0f;

    void Update()
    {
        findz.GetComponent<SpriteRenderer>().sortingOrder = 32767;


        timer +=Time.deltaTime * 5f;
        float t = Mathf.Repeat(timer, 1f);


        if (cd < 0f &&  pec.timeScale != 1)
        {
            GameObject sandy = Instantiate(sandevistanPrefab, pec.GetComponent<Rigidbody2D>().position, Quaternion.identity);

            sandy.GetComponent<SpriteRenderer>().sprite = sprite.sprite;
            sandy.GetComponent<Transform>().localScale = transform.localScale;
            sandy.GetComponent<Transform>().localScale = sprite.transform.lossyScale;

            sandy.GetComponent<SpriteRenderer>().flipX = sprite.flipX;
            sandy.GetComponent<SpriteRenderer>().color = loopGradient.Evaluate(t);

            sandy.GetComponent<SpriteRenderer>().sortingOrder = sprite.sortingOrder - 1;

            hue = Mathf.Repeat(hue + 7f* Time.deltaTime, 1f);

            Color c = Color.HSVToRGB(hue, 1f, 1f);

            // ...
            sandy.GetComponent<SpriteRenderer>().color = c;

            cd = 0.03f;
        }

            cd -= Time.deltaTime;





    }
}
