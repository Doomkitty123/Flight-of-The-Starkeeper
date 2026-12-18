using System.Collections.Generic;
using UnityEngine;


public class MantaMenu : MonoBehaviour
{
    public GameObject uiMenu;
    public bool mantaMenuIsUp;
    public GameObject commandMenu;
    public GameObject rideButton;
    public GameObject getOffButton;
    public GameObject FollowButton;
    public GameObject WanderButton;
    public GameObject SitButton;
    public GameObject FeedButton;
    public Manta aMtaS;
    public float menuDistance;

    public KeyCode interactKey;

    public GameObject Mantas;
    public List <Transform> mantaList;
    public List <Transform> myManta;

    public List<Transform> uiStuff = new List<Transform>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void GetMantas()
    {
        Mantas = GameObject.Find("Sting Ray");
    }
    
    void Start()
    {
        mantaMenuIsUp = false;

        //get menu and button UI assets
        uiMenu = GameObject.Find("UI_Menu");

        for (int i = 0; i < uiMenu.transform.childCount; i++)
        {
            Transform uiThing = uiMenu.transform.GetChild(i).transform;

            uiStuff.Add(uiThing);
        }

        commandMenu = uiMenu.transform.GetChild(3).gameObject;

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
        if(aMtaS != null)
        {
            if (aMtaS.aiDistance <= menuDistance && Input.GetKey(interactKey) && aMtaS.iAmSeen || aMtaS.aiDistance <= menuDistance && Input.GetKey(interactKey) && aMtaS.riding && aMtaS.tamed)
            {
                CommandMenuUp();
            }
        }

        if (Input.GetKey(KeyCode.Escape) && mantaMenuIsUp)
        {
            CommandMenuDown();
        }
    }

    void FixedUpdate()
    {
        CheckMantas();
    }

    void CommandMenuUp()
    {
       mantaMenuIsUp = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        commandMenu.SetActive(true);
        Time.timeScale = 0f;

        if (aMtaS.tamed)
        {
            if (aMtaS.riding)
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

                if (aMtaS.following)
                {
                    FollowButton.SetActive(false);
                    SitButton.SetActive(true);
                    WanderButton.SetActive(true);
                }
                else if (aMtaS.sitting)
                {
                    FollowButton.SetActive(true);
                    SitButton.SetActive(false);
                    WanderButton.SetActive(true);
                }
                else if (aMtaS.wandering)
                {
                    FollowButton.SetActive(true);
                    SitButton.SetActive(true);
                    WanderButton.SetActive(false);
                }

                if (aMtaS.iCanEat)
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

            if(aMtaS.iCanEat)
            {
                FeedButton.SetActive(true);
            }
            else
            {
                FeedButton.SetActive(false);
            }
        }
        
        aMtaS.agent.enabled = false;
    }

    void CommandMenuDown()
    {
        mantaMenuIsUp = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        commandMenu.SetActive(false);
        Time.timeScale = 1f;

        if (!aMtaS.riding)
        {
            aMtaS.agent.enabled = true;
        }
        else
        {
            aMtaS.agent.enabled = false;
        }
        
    }

    public void CommandRide()
    {
        aMtaS.Ride();
        aMtaS.StopAllCoroutines();
        CommandMenuDown();

        aMtaS.swimming = false;
        aMtaS.idle = false;
        aMtaS.following = false;
        aMtaS.eating = false;
    }

    public void CommandGetDown()
    {
        CommandMenuDown();
        aMtaS.GetOff();
    }

    public void CommandEat()
    {
        aMtaS.foodIsReady = true;

        PickupController pCRS = aMtaS.targetFood.gameObject.GetComponent<PickupController>();

        pCRS.Drop();

        CommandMenuDown();
    }

    public void CommandFollow()
    {
        CommandMenuDown();
        aMtaS.CommandFollow();
    }

    public void CommandSit()
    {
        CommandMenuDown();
        aMtaS.CommandSit();
    }

    public void CommandWander()
    {
        CommandMenuDown();
        aMtaS.CommandWander();
    }

    void CheckMantas()
    {       
        mantaList.Clear();
        myManta.Clear();

        for (int i = 0; i < Mantas.transform.childCount; i++)
        {
            Transform stingRay = Mantas.transform.GetChild(i);

            Transform manta = stingRay.GetChild(2);

            mantaList.Add(manta);
        }

        foreach (Transform manta in mantaList)
        {
            if (manta.GetComponent<Manta>().tamed)
            {
                myManta.Add(manta);
            }
        }

        if(myManta.Count > 0)
        {
            aMtaS = myManta[0].GetComponent<Manta>();  
        }
        else
        {
            aMtaS = GetClosestManta(mantaList, this.transform, aMtaS);
        }
    }

    Manta GetClosestManta (List<Transform> mantaList, Transform fromThis, Manta aMtaS)
    {
        Transform activeManta = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = fromThis.position;

        foreach (Transform manta in mantaList)
        {
            Vector3 directionToManta = manta.position - currentPosition;
            float dSqrToManta = directionToManta.sqrMagnitude;

            if(dSqrToManta < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToManta;
                activeManta = manta;

                aMtaS = activeManta.GetComponent<Manta>();
            }
        }

        return aMtaS;
    }
}
