using UnityEngine;

public class RabSubmergeCheck : MonoBehaviour
{
    public Transform radbit;
    private Rabibit rbt;
    public bool meAmTouchWater;

    private void Start()
    {
        rbt = radbit.GetComponent<Rabibit>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = true;
            rbt.submerged = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("water"))
        {
            meAmTouchWater = false;
            rbt.submerged = false;
        }
    }
}
