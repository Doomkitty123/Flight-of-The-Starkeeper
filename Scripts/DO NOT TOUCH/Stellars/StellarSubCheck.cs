using UnityEngine;

public class StellarSubCheck : MonoBehaviour
{
    public Transform stellar;
    private RideableCreature rc;
    public bool meAmTouchWater;

    private void Start()
    {
        rc = stellar.GetComponent<RideableCreature>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = true;
            rc.submerged = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = false;
            rc.submerged = false;
        }
    }
}
