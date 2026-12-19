using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
   [SerializeField] private Transform playertransform;

    Camera cam;

    PlayerMovement pmov;
    // Update is called once per frame
    private void Start()
    {
        cam = GetComponent<Camera>();
        pmov = FindObjectOfType<PlayerMovement>();
    }


    float scale = 1f;
    void Update()
    {
        transform.position = new Vector3(playertransform.position.x, playertransform.position.y + 20, transform.position.z);



        cam.orthographicSize = 75;
    }
}
