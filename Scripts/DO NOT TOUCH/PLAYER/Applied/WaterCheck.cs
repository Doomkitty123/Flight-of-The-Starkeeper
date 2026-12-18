using UnityEngine;

public class WaterCheck : MonoBehaviour
{
    public Transform player;
    private PlayerMovement pM;

    public bool meAmTouchWater;

    private void Start()
    {
        pM = player.GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = true;
            pM.inWater = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater= false; 
            pM.inWater = false;
        }
    }
}
