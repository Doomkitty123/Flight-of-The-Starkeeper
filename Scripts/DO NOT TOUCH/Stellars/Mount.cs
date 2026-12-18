using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Mount : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject mount;
    public GameObject mountFpCam;
    public GameObject mountTpCam;
    public GameObject mountCamBrain;
    RideableCreature rc;

    public List <Transform> diverStuff;
    public GameObject Diver;
    public GameObject DiverFpCam;
    public GameObject DiverTpCam;
    public GameObject DiverCamBrain;
    PlayerMovement dPM;

    public bool mRiding;

    void Start()
    {
        //get mount stuff
        rc = mount.GetComponentInChildren<RideableCreature>();

        //get player/diver stuff
        Diver = GameObject.Find("Diver");

        for (int i = 0; i < Diver.transform.childCount; i++)
        {
            Transform dThing = Diver.transform.GetChild(i);

            diverStuff.Add(dThing);
        }

        DiverFpCam = diverStuff[0].GetChild(0).gameObject;
        DiverTpCam = diverStuff[1].GetChild(0).gameObject;
        DiverCamBrain = diverStuff[3].gameObject;
        dPM = Diver.GetComponentInChildren<PlayerMovement>();

        if(mRiding)
        {
            DiverCamBrain.SetActive(true);
            DiverFpCam.SetActive(true);
            DiverTpCam.SetActive(true);
            dPM.enabled = true;

            mountCamBrain.SetActive(true);
            mountFpCam.SetActive(true);
            mountTpCam.SetActive(true);
            rc.enabled = true;
        }
        else
        {
            DiverCamBrain.SetActive(true);
            DiverFpCam.SetActive(true);
            DiverTpCam.SetActive(true);
            dPM.enabled = true;

            mountCamBrain.SetActive(false);
            mountFpCam.SetActive(false);
            mountTpCam.SetActive(false);
            rc.enabled = false;
        }
    }

    public void MountUp()
    {

        mRiding = true;

        DiverCamBrain.SetActive(false);
        DiverFpCam.SetActive(false);
        DiverTpCam.SetActive(false);
        dPM.enabled = false;

        mountCamBrain.SetActive(true);
        mountFpCam.SetActive(true);
        mountTpCam.SetActive(true);
        rc.enabled = true;
    }

    public void Dismount()
    {
        mRiding=false;

        DiverCamBrain.SetActive(true);
        DiverFpCam.SetActive(true);
        DiverTpCam.SetActive(true);
        dPM.enabled = true;

        mountCamBrain.SetActive(false);
        mountFpCam.SetActive(false);
        mountTpCam.SetActive(false);
        rc.enabled = false;
    }
}
