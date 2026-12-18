using Unity.Cinemachine;
using UnityEngine;

public class LookCheck : MonoBehaviour
{
    public bool isLookingAtStellar;
    public bool lookingAtNothing;
    public bool lookingAtSomething;
    public Camera fpsCam;
    public Transform activeStellar;
    public float lookRange;
    public LayerMask stellars;

    // Update is called once per frame
    void Update()
    {
        //Find the exact hit position using a raycast
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); //Just a ray through the middle of your current view

        //check if ray hits something
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out RaycastHit hit, lookRange))
        {
            targetPoint = hit.point;
            lookingAtSomething = true;
            lookingAtNothing = false;
        }
        else
        {
            targetPoint = ray.GetPoint(lookRange); //Just a point far away from the player
            lookingAtSomething = false;
            lookingAtNothing = true;
        }

        //check if ray hits stellar
        if (Physics.Raycast(ray, out RaycastHit sHit, lookRange, stellars))
        {
            isLookingAtStellar = true;
            activeStellar = sHit.collider.GetComponent<Transform>();
        }
        else
        {
            isLookingAtStellar = false;
            activeStellar = null;
        }
    }
}
