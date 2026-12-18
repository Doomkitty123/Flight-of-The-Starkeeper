using UnityEngine;

public class RabCheck : MonoBehaviour
{
    public Transform radbit;
    public Rabibit rb;
    public bool rabInRange;
    public float inRangeRange;
    public float aiDistance;

    private void Start()
    {
        radbit = GameObject.Find("Radbibit").transform;

        rabInRange = false;
        rb = radbit.GetComponent<Rabibit>();
    }

    private void Update()
    {
        aiDistance = Vector3.Distance(radbit.position, transform.position);

        if(aiDistance <= inRangeRange && rb.going)
        {
            rabInRange=true;
            rb.going=false;
            rb.inRange = true;
        }
    }
}
