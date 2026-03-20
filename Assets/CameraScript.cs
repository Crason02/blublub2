using UnityEngine;
using System.Collections;
public class CameraScript : MonoBehaviour
{
    private Vector3 ogPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        ogPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator shake(float duration, float strength)
    {
        float time = duration;
        while (duration>0)
        {
            //ogPos = player.transform.position;
            transform.position = new Vector3(ogPos.x+Random.Range(-1f, 1f)*strength, ogPos.y+Random.Range(-1f, 1f)*strength, ogPos.z);
            duration-=Time.deltaTime;
            yield return null;
        }
        transform.position = ogPos;
    }
}
