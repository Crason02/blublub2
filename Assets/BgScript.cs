using UnityEngine;
using System.Collections.Generic;

public class BgScript : MonoBehaviour
{
    public Sprite[] rocks;
    public float maxRock;
    public float minRock;
    private float rock;
    public float moveSpeed;
    public float maxOuter;
    public float outer;
    [SerializeField] GameObject outerSpawn;
    public List<GameObject> objects = new List<GameObject>();
    public GameObject toSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (outer<=0)
        {
            GameObject temp = Instantiate(outerSpawn);
            objects.Add(temp);
            temp.GetComponent<OuterScript>().addedSpeed = moveSpeed;
            outer = maxOuter/moveSpeed;
        }
        /*
        if (rock<=0)
        {
            GameObject temp = Instantiate(toSpawn);
            objects.Add(temp);
            temp.GetComponent<BgElementScript>().addedSpeed = moveSpeed;
            temp.GetComponent<BgElementScript>().sr.sprite = rocks[Random.Range(0,rocks.Length)];
            rock = Random.Range(minRock, maxRock);
        }
        */
        outer-=Time.deltaTime;
        rock-=Time.deltaTime;
    }
}
