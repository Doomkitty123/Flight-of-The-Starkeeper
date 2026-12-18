using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SharkMenu : MonoBehaviour
{
    public GameObject uiMenu;
    public bool sharkMenuIsUp;
    public GameObject commandMenu;
    public GameObject rideButton;
    public GameObject getOffButton;
    public GameObject FollowButton;
    public GameObject WanderButton;
    public GameObject SitButton;
    public GameObject FeedButton;
    public Shark aSS;
    public float menuDistance;

    public KeyCode interactKey;

    public GameObject Sharks;
    public List<Transform> sharkList;
    public List<Transform> myShark;

    public List<Transform> uiStuff = new List<Transform>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void GetSharks()
    {
        Sharks = GameObject.Find("Land Shark");
    }

    void Start()
    {
        sharkMenuIsUp = false;

        //get menu and button UI assets
        uiMenu = GameObject.Find("UI_Menu");

        for (int i = 0; i < uiMenu.transform.childCount; i++)
        {
            Transform uiThing = uiMenu.transform.GetChild(i).transform;

            uiStuff.Add(uiThing);
        }

        commandMenu = uiMenu.transform.GetChild(4).gameObject;

        rideButton = commandMenu.transform.GetChild(0).gameObject;
        getOffButton = commandMenu.transform.GetChild(1).gameObject;
        FeedButton = commandMenu.transform.GetChild(2).gameObject;
        FollowButton = commandMenu.transform.GetChild(3).gameObject;
        WanderButton = commandMenu.transform.GetChild(4).gameObject;
        SitButton = commandMenu.transform.GetChild(5).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (aSS != null)
        {
            if (aSS.playerDistance <= menuDistance && Input.GetKey(interactKey) && aSS.iAmSeen || aSS.playerDistance <= menuDistance && Input.GetKey(interactKey) && aSS.riding && aSS.tamed)
            {
                CommandMenuUp();
            }
        }

        if (Input.GetKey(KeyCode.Escape) && sharkMenuIsUp)
        {
            CommandMenuDown();
        }
    }

    void FixedUpdate()
    {
        CheckSharks();
    }

    void CommandMenuUp()
    {
        sharkMenuIsUp = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        commandMenu.SetActive(true);
        Time.timeScale = 0f;

        if (aSS.tamed)
        {
            if (aSS.riding)
            {
                getOffButton.SetActive(true);
                rideButton.SetActive(false);

                FollowButton.SetActive(false);
                SitButton.SetActive(false);
                WanderButton.SetActive(false);
                FeedButton.SetActive(false);
            }
            else
            {
                getOffButton.SetActive(false);
                rideButton.SetActive(true);
                FeedButton.SetActive(true);

                if (aSS.following)
                {
                    FollowButton.SetActive(false);
                    SitButton.SetActive(true);
                    WanderButton.SetActive(true);
                }
                else if (aSS.sitting)
                {
                    FollowButton.SetActive(true);
                    SitButton.SetActive(false);
                    WanderButton.SetActive(true);
                }
                else if (aSS.wandering)
                {
                    FollowButton.SetActive(true);
                    SitButton.SetActive(true);
                    WanderButton.SetActive(false);
                }

                if (aSS.iCanEat)
                {
                    FeedButton.SetActive(true);
                }
                else
                {
                    FeedButton.SetActive(false);
                }
            }
        }
        else
        {
            rideButton.SetActive(false);
            getOffButton.SetActive(false);
            FollowButton.SetActive(false);
            SitButton.SetActive(false);
            WanderButton.SetActive(false);

            if (aSS.iCanEat)
            {
                FeedButton.SetActive(true);
            }
            else
            {
                FeedButton.SetActive(false);
            }
        }

        aSS.agent.enabled = false;
    }

    void CommandMenuDown()
    {
        sharkMenuIsUp = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        commandMenu.SetActive(false);
        Time.timeScale = 1f;

        if (!aSS.riding)
        {
            aSS.agent.enabled = true;
        }
        else
        {
            aSS.agent.enabled = false;
        }

    }

    public void CommandRide()
    {
        aSS.Ride();
        aSS.StopAllCoroutines();
        CommandMenuDown();

        aSS.swimming = false;
        aSS.idle = false;
        aSS.following = false;
        aSS.eating = false;
    }

    public void CommandGetDown()
    {
        CommandMenuDown();
        aSS.GetOff();
    }

    public void CommandEat()
    {
        aSS.foodIsReady = true;

        PickupController pCRS = aSS.targetFood.gameObject.GetComponent<PickupController>();

        pCRS.Drop();

        CommandMenuDown();
    }

    public void CommandFollow()
    {
        CommandMenuDown();
        aSS.CommandFollow();
    }

    public void CommandSit()
    {
        CommandMenuDown();
        aSS.CommandSit();
    }

    public void CommandWander()
    {
        CommandMenuDown();
        aSS.CommandWander();
    }

    void CheckSharks()
    {
        sharkList.Clear();
        myShark.Clear();

        for (int i = 0; i < Sharks.transform.childCount; i++)
        {
            Transform landShark = Sharks.transform.GetChild(i);

            Transform shark = landShark.GetChild(2);

            sharkList.Add(shark);
        }

        foreach (Transform shark in sharkList)
        {
            if (shark.GetComponent<Shark>().tamed)
            {
                myShark.Add(shark);
            }
        }

        if (myShark.Count > 0)
        {
            aSS = myShark[0].GetComponent<Shark>();
        }
        else
        {
            aSS = GetClosestShark(sharkList, this.transform, aSS);
        }
    }

    Shark GetClosestShark(List<Transform> sharkList, Transform fromThis, Shark activeSharkScript)
    {
        Transform activeShark = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = fromThis.position;

        foreach (Transform shark in sharkList)
        {
            Vector3 directionToShark = shark.position - currentPosition;
            float dSqrToShark = directionToShark.sqrMagnitude;

            if (dSqrToShark < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToShark;
                activeShark = shark;

                activeSharkScript = activeShark.GetComponent<Shark>();
            }
        }

        return activeSharkScript;
    }
}
