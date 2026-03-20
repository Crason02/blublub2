using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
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
        rb.linearVelocity = new Vector2(0, speed);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.CompareTag("frontwall")||other.gameObject.CompareTag("Player"))
        {
            if (other.gameObject.CompareTag("Player"))
            {
                other.gameObject.GetComponent<PlayerScript>().hurt();
            }
            Destroy(gameObject);
        }
    }

    private void OnDestroy() {
        
    }
}
