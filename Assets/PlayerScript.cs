using UnityEngine;
using System.Collections;
public class PlayerScript : MonoBehaviour
{
    public bool controllable;
    public string score;
    [SerializeField] GameObject redo;
    [SerializeField] GameObject endHolder;
    public AudioSource aS;
    public AudioSource aSong;
    public AudioClip menuMusic;
    public AudioClip peww; 
    public AudioClip ow; 
    [SerializeField] Rigidbody2D rb;
    [SerializeField] GameObject bullet;
    [SerializeField] GameObject pew;
    [SerializeField] Animator ani;
    [SerializeField] SpriteRenderer sr;
    [SerializeField] SpriteRenderer srWhite;
    public int bulletAmt;
    public float maxCooldown;
    private float cooldown = 0f;
    public float friction;
    public float vspeed;
    public float hspeed;
    public int health;
    private bool isHurt = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aSong = GameObject.Find("blublubSoundtrack").GetComponent<AudioSource>();
        aS = GameObject.Find("realAudioPlayer").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!controllable)
        {
            return;
        }
        rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal")*hspeed, Input.GetAxis("Vertical")*vspeed-0.5f);
        if (Input.GetKey(KeyCode.Space)&&cooldown<=0)
        {
            ani.SetTrigger("spit");
            aS.PlayOneShot(peww);
            Instantiate(pew,transform);
            Instantiate(bullet, transform.position, transform.rotation);
            cooldown=maxCooldown;
        }
        if (cooldown>0)
        {
            cooldown-=Time.deltaTime;
        }
    }

    public void hurt()
    {
        if (isHurt)
        {
            return;
        }
        aS.PlayOneShot(ow);
        StartCoroutine(HitStop(0.2f));
    }

    public IEnumerator HitStop(float freezeTime)
    {
        isHurt = true;
        srWhite.enabled = true;
        sr.enabled = false;
        yield return null;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(freezeTime);
        Time.timeScale = 1f;
        srWhite.enabled = false;
        sr.enabled = true;
        health-=1;
        if (health<=0)
        {
            score = GameObject.Find("Score Display").GetComponent<ScoreScript>().display.text;
            Time.timeScale = 0f;
            aSong.clip = menuMusic;
            aSong.Play(); 
            srWhite.enabled = true;
            sr.enabled = false;
            Time.timeScale = 0f;
            Destroy(GameObject.Find("health"));
            Destroy(GameObject.Find("Score Display"));
            redo.SetActive(true);
            endHolder.SetActive(true);
            Time.timeScale = 0f;
            
        }
        isHurt = false;
        
    }

    public void start()
    {
        controllable = true; 
    }
}
