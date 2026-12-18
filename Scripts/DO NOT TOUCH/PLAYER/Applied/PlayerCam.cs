using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    public float sensX;
    public float sensY;
    public Transform orientation;
    public Transform playerObj;

    public PlayerMovement pM;

    float xRotation;
    float yRotation;
    float zRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        //get mouse input
        float mouseX = Input.GetAxisRaw("Mouse X") *Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        zRotation = mouseX * mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotate cam and orientation

        //cam
        if (!pM.swimming)
        {
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        }

        //orientation
        if (!pM.swimming)
        {
            orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        }
        else
        {
            orientation.rotation = Quaternion.Euler(xRotation, yRotation, zRotation);
        }

        //rotate player object
        Vector3 viewDir = orientation.rotation * Vector3.forward;
        if (viewDir != Vector3.zero)
        {
            playerObj.rotation = orientation.rotation;
        }
    }
}
