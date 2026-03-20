using UnityEngine;
using System.Collections.Generic;

public class BgElementScript : MonoBehaviour
{
    public float baseSpeed = 0f;
    public float addedSpeed = 0f;
    [SerializeField] Rigidbody2D rb;
    public SpriteRenderer sr;
    [SerializeField] BgScript bgs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake() {
        sr = GetComponent<SpriteRenderer>();
        if (Random.Range(0,2)==0)
        {
            transform.position = new Vector2(Random.Range(-10f, -6f), 10f);
        }
        else
        {
            transform.position = new Vector2(Random.Range(6f, 10f), 10f);
        }
        
    }
    void Start()
    {
        bgs = GameObject.Find("BgManager").GetComponent<BgScript>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocity.y!=baseSpeed+addedSpeed)
        {
            rb.linearVelocity = new Vector2(0, baseSpeed+addedSpeed);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.CompareTag("frontwall"))
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy() {
        bgs.objects.Remove(gameObject);
    }
}
