using UnityEngine;

public class ScorePopupScript : MonoBehaviour
{
    public int value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject.Find("Score Display").GetComponent<ScoreScript>().increaseScore(value);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void done()
    {
        Destroy(gameObject);
    }
}
