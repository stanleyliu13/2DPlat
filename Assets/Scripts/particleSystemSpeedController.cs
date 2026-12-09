using System.Collections;
using System.Collections.Generic;
using UnityEditor.U2D.Animation;
using UnityEngine;

public class particleSystemSpeedController : MonoBehaviour
{
    PlayerEnergyControl pec;
    ParticleSystem ps;
    // Start is called before the first frame update
    void Start()
    {
        pec = FindObjectOfType<PlayerEnergyControl>();
        ps = GetComponent<ParticleSystem>();
        mainModule = ps.main;
    }
    float lastTScale;


    ParticleSystem.MainModule mainModule;

    // Update is called once per frame
    void Update()
    {
        lastTScale = pec.timeScale;

            mainModule.simulationSpeed = pec.timeScale * 5;
        
    }
}
