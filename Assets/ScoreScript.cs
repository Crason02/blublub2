using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public int score;
    [SerializeField] GameObject sidePopup;
    public TMP_Text display;
    [SerializeField] Animator ani;
    public List<GameObject> sides = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(everySec());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator everySec()
    {
        while (true)
        {
            score--;
            display.text="";
            for (int x=8; x>score.ToString().Length; x--)
            {
                display.text+="0";
            }
            display.text+=score.ToString();
            yield return new WaitForSeconds(1f);
        }
    }

    public void increaseScore(int increase)
    {
        score+=increase;
        Vector2 tempPos = new Vector2(9f, 10f-sides.Count);
        //GameObject tempSide = Instantiate(sidePopup, tempPos, transform.rotation);
        updateScore();
    }

    private void updateScore()
    {
        ani.SetTrigger("spin");
        display.text="";
        for (int x=8; x>score.ToString().Length; x--)
        {
            display.text+="0";
        }
        display.text+=score.ToString();
    }
}
