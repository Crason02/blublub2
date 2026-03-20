using UnityEngine;
using System.Collections.Generic;

public class OuterScript : MonoBehaviour
{
    public float baseSpeed = 0f;
    public float addedSpeed = 0f;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] BgScript bgs;
    public bool starter = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (!starter)
        {
            transform.position = new Vector2(2.43f, 15f);
        }
        else
        {
            addedSpeed = GameObject.Find("BgManager").GetComponent<BgScript>().moveSpeed;
        }
    }
    void Start()
    {
        bgs = GameObject.Find("BgManager").GetComponent<BgScript>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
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
