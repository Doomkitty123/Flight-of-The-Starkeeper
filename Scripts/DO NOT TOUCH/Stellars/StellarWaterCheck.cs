using UnityEngine;

public class StellarWaterCheck : MonoBehaviour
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
            rc.inWater = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = false;
            rc.inWater = false;
        }
    }
}
