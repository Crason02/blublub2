using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class TutbutScript : MonoBehaviour
{
    public AudioClip aC;
    public AudioClip normMusic;
    public AudioSource aS;
    public AudioSource aSong;
    [SerializeField] Animator end;
    [SerializeField] Animator redo2;
    [SerializeField] GameObject player;
    [SerializeField] GameObject health;
    [SerializeField] GameObject holderholder;
    [SerializeField] GameObject display;
    [SerializeField] Animator titleAni;
    [SerializeField] Animator selfAni;
    [SerializeField] Animator tutAni;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aS = GameObject.Find("realAudioPlayer").GetComponent<AudioSource>();
        aSong = GameObject.Find("blublubSoundtrack").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void next()
    {
        SceneManager.LoadScene("newscene5");
        aS.PlayOneShot(aC);
    }

    public void redo()
    {
        end.SetTrigger("close");
        redo2.SetTrigger("close");
        Destroy(GameObject.Find("Player"));
        Destroy(GameObject.Find("Enemy Holder"));
        Destroy(GameObject.Find("enemyHoldersHolder"));
        StartCoroutine(wait5(1.2f));
        aS.PlayOneShot(aC);
    }

    public void prev()
    {
        SceneManager.LoadScene("startScene");
        aS.PlayOneShot(aC);
    }
    public void play()
    {
        aS.PlayOneShot(aC);
        titleAni.SetTrigger("close");
        selfAni.SetTrigger("close");
        tutAni.SetTrigger("close");
        StartCoroutine(wait(1.3f));
    }
    IEnumerator wait5(float timeFr)
    {
        yield return new WaitForSecondsRealtime(timeFr);
        SceneManager.LoadScene("newscene5");
    }

    IEnumerator wait(float timeFr)
    {
        yield return new WaitForSeconds(timeFr);
        player.SetActive(true);
        display.SetActive(true);
        health.SetActive(true);
        aSong.clip = normMusic;
        aSong.Play(); 
        StartCoroutine(waitMore(2.8f)); 
    }
    IEnumerator waitMore(float timeFr)
    {
        yield return new WaitForSeconds(timeFr);
        holderholder.SetActive(true); 
    }
}
