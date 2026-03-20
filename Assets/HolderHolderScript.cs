using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class HolderHolderScript : MonoBehaviour
{
    public List<holder> holders = new List<holder>();
    public List<wave> waves = new List<wave>();
    public GameObject jellyfish;
    public GameObject spike;
    public GameObject octo;
    public GameObject holderTemplate;
    public Animator ani;
    public string[] aniCues;
    public int width;
    public int height;
    public float xSeperation;
    public float ySeperation;
    public float vDisplacement;
    public int spawnMax;
    public int spawnMin;
    public int waveIndex;
    public int waveProgress;
    public float wait;
    [SerializeField] Transform enemyHolder;
    public class holder
    {
        public bool full;
        public Transform trans;
        public bool left;
        public holder(bool full2, Transform trans2, bool left2)
        {
            full = full2;
            trans = trans2;
            left = left2;
        }
    }
    public class wave
    {
        public int waveWidth;
        public int waveHeight;
        public int waveNum;
        public int waveMin;
        public int waveMax;
        public GameObject[] enemies;
        public float waitTime;
        public wave(int waveWidth2, int waveHeight2, int waveNum2, int waveMin2, int waveMax2, GameObject[] enemies2, float waitTime2)
        {
            waveWidth = waveWidth2;
            waveHeight = waveHeight2;
            waveNum = waveNum2;
            waveMin = waveMin2;
            waveMax = waveMax2;
            enemies = enemies2;
            waitTime = waitTime2;
        }
    }
    void Awake()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loadWave();
        constructWaves();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawnEnemy()
    {
        foreach (holder temp in holders)
        {
            if (!temp.full)
            {
                temp.full=true;
                GameObject temp2 = Instantiate(waves[waveIndex].enemies[Random.Range(0,waves[waveIndex].enemies.Length)],enemyHolder);
                temp2.GetComponent<EnemyScript>().follow(temp.trans);
                temp2.GetComponent<EnemyScript>().left = temp.left;
                temp2.GetComponent<EnemyScript>().index = holders.IndexOf(temp);
                return;
            }
        }
    }

    public int numFull()
    {
        int count = 0;
        foreach (holder temp in holders)
        {
            if (temp.full)
            {
                count++;
            }
        }
        return count;
    }

    public void generateHolders()
    {
        for (int y=height; y>0; y--)
        {
            Vector2 tempPos3 = new Vector2(transform.position.x+0, transform.position.y+vDisplacement-y*ySeperation);
            GameObject reference = Instantiate(holderTemplate,tempPos3,transform.rotation,transform);
            for (int x=1; x<=width; x++)
            {
                Vector2 tempPos = new Vector2(reference.transform.position.x+x*xSeperation, reference.transform.position.y);
                Instantiate(holderTemplate, tempPos, transform.rotation,transform);
                Vector2 tempPos2 = new Vector2(reference.transform.position.x-x*xSeperation, reference.transform.position.y);
                Instantiate(holderTemplate, tempPos2, transform.rotation, transform);
            }
        }
        int tempIndex = 0;
        foreach (Transform child in transform)
        {
            if (tempIndex%2==0)
            {
                holders.Add(new holder(false,child,false));
            }
            else
            {
                holders.Add(new holder(false,child,true));
            }
            
            tempIndex++;
        }
    }

    public void newWave()
    {
        waveProgress++;
        for (int x=0; x<Random.Range(spawnMin,spawnMax+1); x++)
        {
            spawnEnemy();
        }
        ani.SetTrigger(aniCues[Random.Range(0,aniCues.Length)]);
        //spawnMin+=3;
        //spawnMax+=Random.Range(3,6);
        if (waveProgress<=waves[waveIndex].waveNum)
        {
            spawnMin+=2;
            spawnMax+=3;
            StopAllCoroutines();
            StartCoroutine(waitUp(wait));
            Debug.Log("new"+waveIndex);
        }
    }

    public void refill()
    {
        ani.SetTrigger(aniCues[Random.Range(0,aniCues.Length)]);
    }

    public IEnumerator waitUp(float freezeTime)
    {
        yield return null;
        yield return new WaitForSecondsRealtime(freezeTime);
        newWave();
    }

    public IEnumerator waitNew(float freezeTime)
    {
        yield return null;
        yield return new WaitForSecondsRealtime(freezeTime);
        loadWave();
    }
    public IEnumerator waitNew2(float freezeTime)
    {
        yield return null;
        yield return new WaitForSecondsRealtime(freezeTime);
        width=waves[waveIndex].waveWidth;
        height=waves[waveIndex].waveHeight;
        generateHolders();
        spawnMin = waves[waveIndex].waveMin;
        spawnMax = waves[waveIndex].waveMax;
        wait = waves[waveIndex].waitTime;
        waveProgress=0;
        newWave();
    }

    private void constructWaves()
    {
        //width, height, num, min, max, enemies[], waitTime
        waves.Add(new wave(3,5,5,15,20,new GameObject[] {jellyfish},7f));
        waves.Add(new wave(4,6,4,20,27,new GameObject[] {jellyfish, spike, jellyfish},8f));
        waves.Add(new wave(4,5,6,20,27,new GameObject[] {jellyfish, octo, octo, spike},12f));
        waves.Add(new wave(2,6,10,30,35,new GameObject[] {octo, octo},4f));
    }
    
    public void loadWave()
    {
        waveProgress = 0;
        foreach (holder child in holders)
        {
            Destroy(child.trans.gameObject);
        }
        holders = new List<holder>();
        /*
        foreach (Transform child in enemyHolder)
        {
            Destroy(child);
        }
        */
        StartCoroutine(waitNew2(0.1f));
    }

    public void waveDone()
    {
        waveIndex++;
        if (waveIndex>=waves.Count)
        {
            waves.Add(new wave(Random.Range(4,7),Random.Range(5,8),Random.Range(4,8),Random.Range(35,45),Random.Range(45,60),new GameObject[] {jellyfish, spike, octo, octo, spike},Random.Range(7f,13f)));
        }
        StartCoroutine(waitNew(3f));
    }

    private void clearHolders()
    {
        foreach (holder child in holders)
        {
            Destroy(child.trans);
        }
        holders = new List<holder>();
    }
}
