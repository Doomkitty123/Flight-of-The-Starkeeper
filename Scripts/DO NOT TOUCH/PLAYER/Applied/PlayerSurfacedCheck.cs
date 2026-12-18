using UnityEngine;

public class PlayerSurfacedCheck : MonoBehaviour
{
    public Rabibit rb;
    public bool playerIsSurfaced;

    public void Start()
    {
        Transform radbit = GameObject.Find("Radbibit").transform;
        rb = radbit.GetComponent<Rabibit>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsSurfaced = true;
            rb.Psurfaced = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsSurfaced = false;
            rb.Psurfaced = false;            
        }
    }
}
