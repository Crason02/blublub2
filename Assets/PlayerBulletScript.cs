using UnityEngine;

public class PlayerBulletScript : MonoBehaviour
{
    public float speed = 0.01f;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] ParticleSystem ps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(0, -speed);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.CompareTag("backwall")||other.gameObject.CompareTag("enemy"))
        {
            if (other.gameObject.CompareTag("enemy"))
            {
                Instantiate(ps, transform.position, transform.rotation);
            }
            Destroy(gameObject);
        }
    }

    private void OnDestroy() {
        
    }
}
