using UnityEngine;

public class PickupController : MonoBehaviour
{
    public PlayerSwitch ps;
    public Rigidbody rb;
    public BoxCollider coll;
    public Transform player, itemContainer, fpsCam;
    public GameObject researcher;
    public GameObject diver;

    public float pickUpRange;
    public float dropForwardForce, dropUpwardForce;

    public bool equipped;
    public static bool slotFull;
    public static bool slot2Full;
    public static bool slot3Full;
    public static bool slot4Full;
    public static bool slot5Full;

    public bool slotIsFull;
    public bool slotIs2Full;
    public bool slotIs3Full;
    public bool slotIs4Full;
    public bool slotIs5Full;

    public KeyCode pickUp = KeyCode.E;
    public KeyCode drop = KeyCode.Q;
    
    private void Awake()
    {
        //setup
        researcher = GameObject.Find("Researcher");
        diver = GameObject.Find("Diver");

        rb = GetComponent<Rigidbody>();
        coll = GetComponent<BoxCollider>();

        ps = GameObject.Find("PlayerPrefab").GetComponent<PlayerSwitch>();

        if (ps.diverActive)
        {
            player = diver.transform.GetChild(2);
            fpsCam = diver.transform.GetChild(0).GetChild(0);
            itemContainer = fpsCam.GetChild(0);
        }
        if (ps.researcherActive)
        {
            player = researcher.transform.GetChild(2);
            fpsCam = researcher.transform.GetChild(0).GetComponentInChildren<Transform>();
            itemContainer = fpsCam.GetChild(0);
        }

        if (!equipped)
        {
            rb.isKinematic = false;
            coll.isTrigger = false;
            slotFull = false;

            if (!slotFull)
            {
                slot2Full = false;
            }
        }

        if (equipped)
        {
            rb.isKinematic = true;
            coll.isTrigger = true;
            slotFull = true;

            if (slotFull && itemContainer.childCount == 2)
            {
                slotFull = true;
                slot2Full = true;
            }
            else if (itemContainer.childCount == 1)
            {
                slotFull = true;
                slot2Full = false;
            }
        }
    }

    private void Update()
    {
        //check if player is in range and "pickup key" is pressed
        Vector3 distanceToPlayer = player.position - transform.position;

        if (!equipped && distanceToPlayer.magnitude <= pickUpRange && Input.GetKeyDown(pickUp) && !slotFull && !slot2Full)
        {
            PickUp();
        }
        else if (!equipped && distanceToPlayer.magnitude <= pickUpRange && Input.GetKeyDown(pickUp) && slotFull && !slot2Full)
        {
            PickUp();
        }

        //Drop if equipped and "Q" is pressed
        if (equipped && Input.GetKeyDown(drop)) Drop();

        slotIsFull = slotFull;
        slotIs2Full = slot2Full;
        slotIs3Full = slot3Full;
        slotIs4Full = slot4Full;
        slotIs5Full = slot5Full;
    }

    public void PickUp()
    {
        equipped = true;
        slotFull = true;

        //make Rigidbody kinematic and Box Collider a trigger
        rb.isKinematic = true;
        coll.isTrigger = true;

        //make weapon a child of the camera and move it to default position
        transform.SetParent(itemContainer);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(Vector3.zero);

        if (itemContainer.childCount < 2)
        {
            slot2Full = false;
        }
        else if (itemContainer.childCount >= 2)
        {
            slot2Full = true;
            slotFull = true;
        }

    }

    public void Drop()
    {
        equipped = false;
        slot2Full = false;

        //make Rigidbody not kinematic and Box Collider not a trigger
        rb.isKinematic = false;
        coll.isTrigger = false;

        //set parent to null
        transform.SetParent(null);

        //gun carries momentum of player
        rb.linearVelocity = player.GetComponent<Rigidbody>().linearVelocity;

        ////Addforce
        //rb.AddForce(fpsCam.forward * dropForwardForce, ForceMode.Impulse);
        //rb.AddForce(fpsCam.up * dropUpwardForce, ForceMode.Impulse);
        ////add random rotation
        //float random = Random.Range(-1f, 1f);
        //rb.AddTorque(new Vector3(random, random, random) * 10);

        if (itemContainer.childCount <= 0)
        {
            slotFull = false;
            slot2Full = false;
        }
        else if (itemContainer.childCount > 0)
        {
            slotFull = true;
        }
    }
}
