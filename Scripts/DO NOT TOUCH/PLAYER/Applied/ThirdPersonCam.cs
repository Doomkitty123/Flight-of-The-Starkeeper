using DG.Tweening;
using UnityEngine;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform player;
    public Transform playerObj;
    public Rigidbody rb;
    public PlayerMovement pm;
    public float rotationSpeed;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        //rotate orientation
        Vector3 viewDir;

        if (!pm.swimming)
        {
            viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        }
        else
        {
            viewDir = player.position - new Vector3(transform.position.x, transform.position.y, transform.position.z);
        }
        
        orientation.forward = viewDir.normalized;

        //rotate player object
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        float jumpInput = Input.GetAxis("Jump");

        Vector3 inputDir;

        if (!pm.swimming)
        {
            inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput;
        }
        else
        {
            inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput + orientation.up * jumpInput;
        }

        if(inputDir != Vector3.zero)
        {
            playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
        }
    }
}
