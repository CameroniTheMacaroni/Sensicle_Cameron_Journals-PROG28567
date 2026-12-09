using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Distraction : MonoBehaviour
{
    public GameObject minigameScreen;
    public List<GameObject> flies;
    public GameObject player;

    public Vector2 placeThatTheThingIsAt;

    public float collectDistance = 1;
    public bool minigameIsHappening;
    public bool FliesAreStillAlive;
    public bool canCollect;
    public bool minigameJustEnded;
    public bool stillInRange;

    public bool testForRange;

    void Start()
    {
        placeThatTheThingIsAt = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (Vector2.Distance(placeThatTheThingIsAt, (Vector2)player.transform.position) < collectDistance && !minigameIsHappening && minigameJustEnded)
        {
            if (canCollect && !minigameIsHappening)
            {
                testForRange = true;
                minigameJustEnded = false;
                minigameScreen.SetActive(true);
                minigameIsHappening = true;

                for (int i = 0; i < flies.Count; i++)
                {
                    flies[i].SetActive(true);
                    //flies[i].GetComponent<Flies>().startMoving(placeThatTheThingIsAt);
                }
            }
            
        }

        stillInRange = Vector2.Distance(placeThatTheThingIsAt, (Vector2)player.transform.position) < collectDistance;
        //Debug.Log(Vector2.Distance(placeThatTheThingIsAt, (Vector2)player.transform.position) + " " + placeThatTheThingIsAt + " " + (Vector2)player.transform.position);

        //if (stillInRange && minigameJustEnded)
        //{
        //    canCollect = false;
        //}
        //else
        //{
        //    canCollect = true;
        //}

        if (testForRange)
        {
            if (stillInRange)
            {
                canCollect = false;
            }
            else
            {
                canCollect = true;
                testForRange = false;
            }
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
            minigameJustEnded = true;
        }
        else
        {
            minigameIsHappening= true;
        }
    }
}
