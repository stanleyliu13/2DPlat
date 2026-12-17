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

    void Update()
    {
        transform.position = new Vector3(playertransform.position.x, playertransform.position.y + 20, transform.position.z);

        float scale = 1f;
        scale = Mathf.Abs(pmov.rb.velocity.x / 500f);
        scale = Mathf.Clamp(scale, 1f, 3f);
        

        cam.orthographicSize = 75 * scale;
    }
}
