using UnityEngine;
using TMPro;
public class EndScoreScript : MonoBehaviour
{
    public TMP_Text display;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        display.text = GameObject.Find("Player").GetComponent<PlayerScript>().score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
