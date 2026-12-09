using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wallMover : MonoBehaviour
{
    // Start is called before the first frame update
    BoxCollider2D coll;
    public int vertDirMove;
    public int horizDirMove;

    float timerSinceAlive = 0f;

    public float heightScale = 1f;
    public float widthScale = 1f;
    float speedScale = 1f;

    PlayerEnergyControl pec;
    public float speed;

    private void Start()
    {
        speedScale = 1f;
        pec = FindObjectOfType<PlayerEnergyControl>();
        coll = GetComponent<BoxCollider2D>();
        timerSinceAlive = 0f;
    }

    // Update is called once per frame
    void Update()
    {

            timerSinceAlive += Time.deltaTime * pec.timeScale;
        if (vertDirMove != 0)transform.localScale = new Vector3(300 * widthScale, 60 * heightScale, 1);
            if(horizDirMove !=0)transform.localScale = new Vector3(60 * widthScale, 300 * heightScale, 1);

            if(timerSinceAlive > 6f)
            {
                Destroy(this.gameObject);
        }
    }

    private void FixedUpdate()
    {
        Vector2 target = new Vector2(horizDirMove, vertDirMove) * 10000;
        transform.position = Vector2.MoveTowards(transform.position, target, Time.deltaTime * pec.timeScale * speed / 2) * speedScale;
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && gameObject.activeInHierarchy)
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && gameObject.activeInHierarchy)
        {
            collision.gameObject.transform.SetParent(null);

        }
    }
    /*

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.transform.parent == null )
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(null);

        }
    }
    */
}
