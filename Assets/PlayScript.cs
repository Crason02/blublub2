using UnityEngine;

public class PlayScript : MonoBehaviour
{
    [SerializeField] Animator titleAni;
    [SerializeField] Animator selfAni;
    [SerializeField] Animator tutAni;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void play()
    {
        titleAni.SetTrigger("close");
        selfAni.SetTrigger("close");
        tutAni.SetTrigger("close");
    }
}
