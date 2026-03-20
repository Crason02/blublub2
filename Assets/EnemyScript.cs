using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public AudioSource aS;
    public AudioClip hit;
    public AudioClip die;
    public bool left;
    public bool divable = false;
    public float diving = -1f;
    private Vector3 diveFollow;
    public Transform trans;
    public Transform spriteTrans;
    private bool diveFollowing = false;
    private bool diveHittable = true;
    private float diveSpeed = 1f;
    [SerializeField] GameObject diveHb;
    private Vector3 diveDirection;
    public bool following = false;
    public float speed = 5f;
    public int health;
    public Animator ani;
    public Animator spriteAni;
    public float shootingCooldown;
    private float cooldown;
    public int index;
    private bool killable = false;
    [SerializeField] GameObject bullet;
    [SerializeField] GameObject deathParticle;
    [SerializeField] GameObject scoreParticle;
    public float score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aS = GameObject.Find("realAudioPlayer").GetComponent<AudioSource>();
        cooldown = Random.Range(0f, shootingCooldown);
        if (divable)
        {
            diving = Random.Range(4f, 30f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (following)
        {
            transform.position = Vector3.Lerp(transform.position, trans.position, Time.deltaTime*speed);
            if (cooldown<=0)
            {
                Instantiate(bullet, transform.position, transform.rotation);
                cooldown = shootingCooldown;
            }
            else
            {
                cooldown-=Time.deltaTime;
            }
            if (divable)
            {
                diving-=Time.deltaTime;
                if (diving<=0)
                {
                    following = false;
                    if (left)
                    {
                        ani.SetTrigger("diveLeft");
                    }
                    else
                    {
                        ani.SetTrigger("diveRight");
                    }
                    spriteAni.SetTrigger("diveLeft");
                    
                }
            }
            
        }else if(diveFollowing)
        {
            transform.position += diveDirection * speed * diveSpeed * Time.deltaTime;
            if (diveSpeed<2)
            {
                diveSpeed+=0.025f;
            }
            float angle = Mathf.Atan2(diveDirection.y, diveDirection.x) * Mathf.Rad2Deg;
            spriteTrans.rotation = Quaternion.Lerp(spriteTrans.rotation, Quaternion.Euler(0, 0, angle - 90f), 0.01f);
            if (transform.position.y<-9)
            {
                Destroy(gameObject);
            }
        }
    }

    public void follow(Transform trans2)
    {
        trans = trans2;
        following = true;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("bullet"))
        {
            //StartCoroutine(GameObject.Find("Main Camera").GetComponent<CameraScript>().shake(0.0005f,0.1f));
            ani.SetTrigger("hit");
            killable = true;
            health-=1;
            if (health<=0)
            {
                aS.PlayOneShot(die);
                Destroy(gameObject);
            }
            else
            {
                aS.PlayOneShot(hit);
            }
        }
        if (other.CompareTag("enemyBorder"))
        {
            Destroy(gameObject);
        }
        if (other.gameObject==GameObject.Find("Player")&&diveHittable)
        {
            other.gameObject.GetComponent<PlayerScript>().hurt();
            diveHittable=false;
        }
    }

    private void OnDestroy() {
        GameObject.Find("EnemyHoldersHolder").GetComponent<HolderHolderScript>().holders[index].full = false;
        HolderHolderScript script = GameObject.Find("EnemyHoldersHolder").GetComponent<HolderHolderScript>();
        if (script.numFull()==0&&script.waveProgress>script.waves[script.waveIndex].waveNum)
        {
            script.waveDone();
        }
        if (!killable)
        {
            return;
        }
        Instantiate(deathParticle,transform.position,Quaternion.Euler(0, 0, 0));
        Instantiate(scoreParticle,transform.position,Quaternion.Euler(0, 0, 0));
    }

    public void toggleFollow()
    {
        diveFollow = GameObject.Find("Player").transform.position;
        diveDirection = (diveFollow - transform.position).normalized;
        float angle = Mathf.Atan2(diveDirection.y, diveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        //spriteTrans.rotation = Quaternion.Euler(0, 0, angle - 90f);
        diveFollowing = true;
        diveHb.SetActive(true);
    }
}
