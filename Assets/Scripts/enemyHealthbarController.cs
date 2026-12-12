using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class enemyHealthbarController : MonoBehaviour
{
    // Start is called before the first frame update

    Slider slider;

    public double healthmaxval;
    public double healthcurval;
    UniHpManager hpManager;
    void Start()
    {

        slider = GetComponent<Slider>();
        hpManager = GetComponentInParent<UniHpManager>();

        
    }

    // Update is called once per frame
    void Update()
    {



        healthcurval = hpManager.hp;
        healthmaxval = hpManager.maxHP;


        slider.value = (float)healthcurval;
        slider.maxValue = (float)healthmaxval;
        

        transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x)* Mathf.Sign(transform.root.localScale.x), transform.localScale.y) ;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        //Debug.Log(slider.value);
    }


}
