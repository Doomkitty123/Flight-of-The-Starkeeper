using System.Collections.Generic;
using UnityEngine;

public class TakePhoto : MonoBehaviour
{
    public CamSwitch cs;
    public KeyCode pullUpCam;
    public KeyCode lockKey;
    //public GameObject CameraOverlay
    public GameObject camCam;
    public PlayerMovement pm;
    public PlayerCam pc;
    public Transform currentTarget;
    public int selectedTarget;
    public bool lockedIn;
    public bool inCam;
    public float camRange;
    public LayerMask stellars;
    public Transform camPoint;

    float mouseInput;

    public List<Transform> visibleTargets = new List<Transform>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inCam = false;

        SelectTarget();
    }

    // Update is called once per frame
    void Update()
    {
        mouseInput = Input.GetAxis("Fire1");

        if (Input.GetKey(pullUpCam) && !inCam)
        {
            if (cs.firstPerson)
            {
                PullUpCam();
            }
            else
            {
                SwapToFirstPerson();
            }
        }

        if(inCam)
        {
            InCam();
        }

        if (lockedIn)
        {
            LockToTarget();
        }
    }

    private void FixedUpdate()
    {
        CheckForTargets();

        int previousSelectedTarget = selectedTarget;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if(selectedTarget >= visibleTargets.Count)
            {
                selectedTarget = 0;
            }
            else
            {
                selectedTarget++;
            }
        }

        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if(selectedTarget <= 0)
            {
                selectedTarget = visibleTargets.Count - 1;
            }
            else
            {
                selectedTarget--;
            }
        }

        if (previousSelectedTarget != selectedTarget)
        {
            SelectTarget();
        }

    }

    void SwapToFirstPerson()
    {
        cs.camRadius = cs.minRadius;

        Invoke(nameof(pullUpCam), 0.5f);
    } 

    void PullUpCam()
    {
        inCam = true;
        //insert code here that summons the camera overlay
        pm.enabled = false;
        cs.enabled = false;
    }
    void InCam()
    {
        if (Input.GetKey(lockKey) && !lockedIn && currentTarget != null)
        {
            lockedIn = true;
            pc.enabled = false;
        }
        else if (Input.GetKey(lockKey) && lockedIn)
        {
            lockedIn = false;
            pc.enabled = true;   
        }

        if (Input.GetKey(KeyCode.Escape))
        {
            PutDownCam();
        }

        if (mouseInput > 0)
        {
            TakePicture();
        }
    }

    void PutDownCam()
    {
        inCam = false;
        //insert code here to un-summon camera overlay
        pm.enabled = true;
        cs.enabled = true;
    }

    void SelectTarget()
    {
        int i = 0;

        foreach (Transform target in visibleTargets)
        {
            if(i == selectedTarget)
            {
                currentTarget = target;                
            }

            i++;            
        }        
    }

    void LockToTarget()
    {
        camCam.transform.LookAt(currentTarget);

        if(mouseInput > 0)
        {
            TakePicture();
        }
    }

    void TakePicture()
    {
        Debug.Log("Photo Taken");
    }

    private void CheckForTargets()
    {
        visibleTargets.Clear();

        Collider[] targetsInRange = Physics.OverlapSphere(camPoint.position, camRange, stellars);

        for (int i = 0; i < targetsInRange.Length; i++)
        {
            Transform target;
            
            target = targetsInRange[i].transform;

            visibleTargets.Add(target);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        //Gizmos.DrawWireSphere(camPoint.position, camRange);
    }
}
