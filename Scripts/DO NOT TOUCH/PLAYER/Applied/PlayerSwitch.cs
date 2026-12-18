using TMPro;
using UnityEngine;

public class PlayerSwitch : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float switchCooldown;
    bool readyToSwitch;
    public GameObject Researcher;
    public GameObject researchFpCam;
    public GameObject researchTpCam;
    public GameObject researchCamBrain;
    PlayerMovement rPM;
    public Transform rPlayer;

    public GameObject Diver;
    public GameObject DiverFpCam;
    public GameObject DiverTpCam;
    public GameObject DiverCamBrain;
    PlayerMovement dPM;
    public Transform dPlayer;

    public bool diverActive;
    public bool researcherActive;

    public Transform switchPoint;
    public float switchDis;

    Transform player;
    Rabibit rs;

    public KeyCode interactKey;

    float pDistance;

    void Start()
    {
        switchPoint = GameObject.Find("Switchpoint").transform;
        rPM = Researcher.GetComponentInChildren<PlayerMovement>();
        dPM = Diver.GetComponentInChildren<PlayerMovement>();

        rs = GameObject.Find("Radbibit").GetComponent<Rabibit>();


        if (diverActive)
        {
            SwitchToDiver();
        }
        
        if (researcherActive)
        {
            SwitchToResearcher();
        }

        readyToSwitch = true;
    }

    // Update is called once per frame
    void Update()
    {
        pDistance = Vector3.Distance(player.position, switchPoint.position);
    }

    private void LateUpdate()
    {
        if (Input.GetKey(interactKey) && pDistance <= switchDis && diverActive && !researcherActive && readyToSwitch)
        {
            readyToSwitch = false;

            SwitchToResearcher();
            Invoke(nameof(Reset), switchCooldown);
        }
        else if (Input.GetKey(interactKey) && pDistance <= switchDis && researcherActive && !diverActive && readyToSwitch)
        {
            readyToSwitch = false;

            SwitchToDiver();
            Invoke(nameof(Reset), switchCooldown);
        }
    }

    void SwitchToDiver()
    {
        diverActive = true;
        researcherActive = false;
        player = dPlayer;

        DiverCamBrain.SetActive(true);
        DiverFpCam.SetActive(true);
        DiverTpCam.SetActive(true);
        dPM.enabled = true;

        researchCamBrain.SetActive(false);
        researchFpCam.SetActive(false);
        researchTpCam.SetActive(false);
        rPM.enabled = false;

        rs.SwitchPlayers();
    }
    
    void SwitchToResearcher()
    {
        researcherActive = true;
        diverActive = false;
        player = rPlayer;
        
        DiverCamBrain.SetActive(false);
        DiverFpCam.SetActive(false);
        DiverTpCam.SetActive(false);
        dPM.enabled = false;

        researchCamBrain.SetActive(true);
        researchFpCam.SetActive(true);
        researchTpCam.SetActive(true);
        rPM.enabled = true;

        rs.SwitchPlayers();
    }

    private void Reset()
    {
        readyToSwitch = true;
    }
}
