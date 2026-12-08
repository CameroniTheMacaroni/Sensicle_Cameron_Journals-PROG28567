using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Distraction : MonoBehaviour
{
    public GameObject minigameScreen;
    public List<GameObject> flies;
    public GameObject player;

    public float collectDistance = 1;
    public bool minigameIsHappening;
    public bool FliesAreStillAlive;
    public bool canCollect;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //player.transform.position = flies[0].gameObject.GetComponent<Flies>().referencePoint;
        Debug.Log(canCollect);

        if (Vector2.Distance((Vector2)transform.position, (Vector2)player.transform.position) < collectDistance && !minigameIsHappening)
        {
            if (canCollect && !minigameIsHappening)
            {
                minigameScreen.SetActive(true);
                minigameIsHappening = true;
                canCollect = false;

                for (int i = 0; i < flies.Count; i++)
                {
                    flies[i].SetActive(true);
                }
            }
            
        }
        else
        {
            canCollect = true;
        }

        if (minigameIsHappening)
        {
            if (flies[0].activeInHierarchy || flies[1].activeInHierarchy || flies[2].activeInHierarchy || flies[3].activeInHierarchy)
            {
                FliesAreStillAlive = true;
            }
            else
            {
                FliesAreStillAlive= false;
            }
        }

        if (!flies[0].activeInHierarchy && !flies[1].activeInHierarchy && !flies[2].activeInHierarchy && !flies[3].activeInHierarchy)
        {
            minigameScreen.SetActive(false);
            minigameIsHappening = false;
            Debug.Log("asdf");
        }
        else
        {
            minigameIsHappening= true;
            canCollect = false;
        }
    }
}
