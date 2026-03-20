using UnityEngine;

public class diveEnemyScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void toggle()
    {
        transform.parent.gameObject.GetComponent<EnemyScript>().toggleFollow();
    }
}
