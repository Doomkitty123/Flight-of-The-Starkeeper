using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CommandMenu : MonoBehaviour
{
    public bool commandMenuIsUp;
    public bool retrieveMenuIsUp;
    public GameObject uiMenu;
    public GameObject commandMenu;
    public GameObject retrieveCommandMenu;
    public GameObject rideButton;
    public GameObject getOffButton;
    public GameObject feedButton;
    public GameObject rescueButton;
    public GameObject followButton;
    public GameObject sitButton;
    public Transform radbit;
    private Rabibit rs;
    public Manta mta;
    public Shark srk;
    public float menuDistance;
    private MantaMenu mantaMenu;
    private SharkMenu sharkMenu;

    public KeyCode interactKey;

    public List<Transform> uiStuff = new List<Transform>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radbit = GameObject.Find("Radbibit").transform;
        mantaMenu = transform.GetComponent<MantaMenu>();
        sharkMenu = transform.GetComponent<SharkMenu>();
        mta = mantaMenu.aMtaS;
        srk = sharkMenu.aSS;
        rs = radbit.GetComponent<Rabibit>();
        srk = sharkMenu.aSS;
        retrieveMenuIsUp = false;
        commandMenuIsUp = false;

        //get menu and button UI assets
        uiMenu = GameObject.Find("UI_Menu");

        for (int i = 0; i < uiMenu.transform.childCount; i++)
        {
            Transform uiThing = uiMenu.transform.GetChild(i).transform;

            uiStuff.Add(uiThing);
        }

        commandMenu = uiMenu.transform.GetChild(2).gameObject;
        retrieveCommandMenu = uiMenu.transform.GetChild(1).gameObject;

        rideButton = commandMenu.transform.GetChild(0).gameObject;
        getOffButton = commandMenu.transform.GetChild(1).gameObject;
        feedButton = commandMenu.transform.GetChild(2).gameObject;
        rescueButton = commandMenu.transform.GetChild(3).gameObject;
        followButton = commandMenu.transform.GetChild(4).gameObject;
        sitButton = commandMenu.transform.GetChild(5).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        mta = mantaMenu.aMtaS;
        srk = sharkMenu.aSS;

        if (rs.aiDistance <= menuDistance && Input.GetKey(interactKey) && rs.iAmSeen || rs.aiDistance <= menuDistance && Input.GetKey(interactKey) && rs.riding)
        {
            if(rs.retrieving && !retrieveMenuIsUp)
            {
                RetriveMenuUp();
            }
            else if (!commandMenuIsUp && !rs.retrieving && !mta.riding && !srk.riding)
            {
                CommandMenuUp();
            }
        }

        if(Input.GetKey(KeyCode.Escape) && retrieveMenuIsUp)
        {
            RetriveMenuDown();
        }
        else if (Input.GetKey(KeyCode.Escape) && commandMenuIsUp)
        {
            CommandMenuDown();
        }
    }

    void CommandMenuUp()
    {
        commandMenuIsUp = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        commandMenu.SetActive(true);
        Time.timeScale = 0f;

        if(rs.riding)
        {
            getOffButton.SetActive(true);
            rideButton.SetActive(false);
            feedButton.SetActive(false);
            rescueButton.SetActive(false);
            followButton.SetActive(false);
            sitButton.SetActive(false);
        }
        else
        {
            getOffButton.SetActive(false);
            rideButton.SetActive(true);
            rescueButton.SetActive(true);
            followButton.SetActive(true);
            sitButton.SetActive(true);

            if (rs.iCanEat)
            {
                feedButton.SetActive(true);
            }
            else
            {
                feedButton.SetActive(false);
            }
        }

        rs.agent.enabled = false;
    }

    void CommandMenuDown()
    {
        commandMenuIsUp = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        commandMenu.SetActive(false);
        Time.timeScale = 1f;

        rs.agent.enabled = true;
    }

    public void CommandRide()
    {
        rs.Ride();
        rs.StopAllCoroutines();
        CommandMenuDown();

        rs.walking = false;
        rs.chasing = false;
        rs.idle = false;
        rs.following = false;
        rs.eating = false; 
    }

    public void CommandGetDown()
    {
        CommandMenuDown();
        rs.GetOff();
    }

    public void CommandTakeToSurface()
    {
        rs.Rescue();
        CommandMenuDown();
    }

    public void CommandEat()
    {
        rs.foodIsReady = true;

        PickupController pCRS = rs.targetFood.gameObject.GetComponent<PickupController>();

        pCRS.Drop();

        CommandMenuDown();
    }

    public void CommandFollow()
    {
        CommandMenuDown();
        rs.CommandFollow();
    }

    public void CommandSit()
    {
        CommandMenuDown();
        rs.CommandSit();
    }

    void RetriveMenuUp()
    {
        retrieveMenuIsUp = true;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        retrieveCommandMenu.SetActive(true);
        Time.timeScale = 0f;
    }
    void RetriveMenuDown()
    {
        retrieveMenuIsUp = false;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        retrieveCommandMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void CommandVeg()
    {
        RetriveMenuDown();

        rs.retrieving = false;
        rs.going = true;
        rs.herb = true;
        rs.RVeg();
        
        //MOVE BUNNY A BIT TO MAKE IT MOVE FOR FUCK'S SAKE.
        radbit.transform.position = radbit.transform.position + new Vector3(0.1f, 0, 0.1f);
    }
    public void CommandMeat()
    {
        RetriveMenuDown();

        rs.retrieving = false;
        rs.going = true;
        rs.meat = true;
        rs.RMeat();

        radbit.transform.position = radbit.transform.position + new Vector3(0.1f, 0, 0.1f);
    }
    public void CommandKibble()
    {
        RetriveMenuDown();

        rs.retrieving = false;
        rs.going = true;
        rs.kibble = true;
        rs.RKib();

        radbit.transform.position = radbit.transform.position + new Vector3(0.1f, 0, 0.1f);
    }
}
