using UnityEngine;
using DG.Tweening;

public class CreatureTPCamera : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform creature;
    public Transform creatureObj;
    public Rigidbody rb;
    public RideableCreature rc;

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

        if (!rc.swimming)
        {
            viewDir = creature.position - new Vector3(transform.position.x, creature.position.y, transform.position.z);
        }
        else
        {
            viewDir = creature.position - new Vector3(transform.position.x, transform.position.y, transform.position.z);
        }

        orientation.forward = viewDir.normalized;

        //rotate creature object
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        float jumpInput = Input.GetAxis("Jump");

        Vector3 inputDir;

        if (!rc.swimming)
        {
            inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput;
        }
        else
        {
            inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput + orientation.up * jumpInput;
        }

        if (inputDir != Vector3.zero)
        {
            creatureObj.forward = Vector3.Slerp(creatureObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
        }

        if (rc.dashing)
        {
            creatureObj.forward = Vector3.Slerp(creatureObj.forward, transform.forward, Time.deltaTime * rotationSpeed);
        }
    }
}
