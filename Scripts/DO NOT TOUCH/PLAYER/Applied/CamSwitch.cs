using DG.Tweening;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.PostProcessing;

public class CamSwitch : MonoBehaviour
{
    public bool firstPerson;
    public bool ThirdPerson;
    
    public GameObject tpCam;
    public GameObject fpCam;
    public Transform fpCameraHolder;
    public Transform fpCamPos;
    public Transform tpCameraHolder;
    public Transform tpCamPos;
    public Transform player;

    public float scrollSens;
    public float camRadius;
    public float maxRadius;
    public float minRadius;
    public float defaultFOV;
    CinemachineCamera cinCam;
    Camera cam;



    //public GameObject head;
    //public GameObject hair;
    //public GameObject eyes;

    float currentDis;

    public float smoothTime;

    public Transform orientation;

    private CinemachineOrbitalFollow orbitalFollow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultFOV = GetComponent<Camera>().fieldOfView;

        orbitalFollow = tpCam.GetComponent<CinemachineOrbitalFollow>();

        cam = transform.GetComponent<Camera>();


        if (camRadius <= minRadius + 1f)
        {
            firstPerson = true;
            ThirdPerson = false;

            tpCam.SetActive(false);
            fpCam.SetActive(true);

            cinCam = fpCam.GetComponent<CinemachineCamera>();

            // hair.SetActive(false);
            // eyes.SetActive(false);

            // if(head != null)
            // {
            //     head.SetActive(false);                
            // }
        }

        if (camRadius > minRadius + minRadius)
        {
            firstPerson = false;
            ThirdPerson = true;

            tpCam.SetActive(true);
            fpCam.SetActive(false);

            cinCam = tpCam.GetComponent<CinemachineCamera>();

            // hair.SetActive(true);
            // eyes.SetActive(true);

            // if(head != null)
            // {
            //     head.SetActive(true);                
            // }
        }
    }

    void Update()
    {
        //get third person camera look direction
        Vector3 tpViewDir = player.position - new Vector3(tpCam.transform.position.x, player.position.y, tpCam.transform.position.z);

        //get first person camera look direction
        Vector3 fpViewDir = fpCam.transform.forward;

        if (firstPerson)
        {
            fpCameraHolder.rotation = Quaternion.LookRotation(fpCam.transform.forward, Vector3.up);
            fpCameraHolder.position = fpCam.transform.position;

            tpCameraHolder.rotation = tpCamPos.rotation;
            tpCameraHolder.position = tpCamPos.position;

            tpCam.transform.position = tpCameraHolder.position;
            tpCam.transform.rotation = tpCameraHolder.rotation;
        }
        else if (ThirdPerson)
        {
            tpCameraHolder.rotation = Quaternion.LookRotation(tpCam.transform.forward, Vector3.up);
            tpCameraHolder.position = tpCam.transform.position;

            fpCameraHolder.rotation = fpCamPos.rotation;
            fpCameraHolder.position = fpCamPos.position;

            fpCam.transform.position = fpCameraHolder.position;
            fpCam.transform.rotation = fpCameraHolder.rotation;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //get mouse input
        float mouseScroll = Input.GetAxisRaw("Mouse ScrollWheel") * Time.deltaTime * scrollSens;

        //get current camera distance
        currentDis = orbitalFollow.Radius;

        camRadius += mouseScroll;
        camRadius = Mathf.Clamp(camRadius, minRadius, maxRadius);

        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            camRadius = Mathf.Lerp(camRadius, camRadius++, smoothTime);
        }

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            camRadius = Mathf.Lerp(camRadius, camRadius--, smoothTime);
        }
    }

    void LateUpdate()
    {
        //move camera
        orbitalFollow.Radius = Mathf.Lerp(currentDis, camRadius, smoothTime);

        //check for switch
        CameraSwitch();
    }

   public void CameraSwitch()
    {
        if(camRadius <= minRadius + 1f)
        {
            firstPerson = true;
            ThirdPerson = false;

            tpCam.SetActive(false);
            fpCam.SetActive(true);

            cinCam = fpCam.GetComponent<CinemachineCamera>();

            // hair.SetActive(false);
            // eyes.SetActive(false);

            // if(head != null)
            // {
            //     head.SetActive(false);                
            // }
        }

        if (camRadius > minRadius + minRadius)
        {
            firstPerson = false;
            ThirdPerson = true;

            tpCam.SetActive(true);
            fpCam.SetActive(false);

            cinCam = tpCam.GetComponent<CinemachineCamera>();

            // hair.SetActive(true);
            // eyes.SetActive(true);

            // if(head != null)
            // {
            //     head.SetActive(true);                
            // }
        }
    }

    //fov stuff
    public void DoFOV(float fov, float duration)
    {
        DOTween.To(
            () => cinCam.Lens.FieldOfView,
            x => {
                var lens = cinCam.Lens;
                lens.FieldOfView = x;
                cinCam.Lens = lens;
            },
            fov,
            duration
        );
    }
}
