using UnityEngine;
using TMPro;
public class HealthScript : MonoBehaviour
{
    [SerializeField] TMP_Text self;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        self.text = "x "+GameObject.Find("Player").GetComponent<PlayerScript>().health;
    }
}
