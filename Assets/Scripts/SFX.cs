using UnityEngine;

public class SFX : MonoBehaviour
{
    // Start is called before the first frame update
    public AudioSource source;
     public AudioClip clip;
    PlayerMovement findz;
    [SerializeField] AudioClip projection;
    void Start()
    {
        source = GetComponent<AudioSource>();
        findz = FindObjectOfType<PlayerMovement>();
        //source.PlayOneShot(projection);
        source.loop = false;
    }

    float vol = 0f;

    // Update is called once per frame
    void Update()
    {

        //source.loop = true;

        if (Input.GetKeyDown(KeyCode.G) && !source.isPlaying){
            //source.PlayOneShot(clip);
        }

    }
}
