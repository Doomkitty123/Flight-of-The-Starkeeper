using UnityEngine;

public class FindTest : MonoBehaviour
{
    public GameObject tank;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tank = GameObject.Find("Tank");
    }

    // Update is called once per frame
    void Update()
    {
        tank = GameObject.Find("Tank");

    }
}
