using System.Collections.Generic;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    public List<Transform> items = new List<Transform>();
    public int selectedItem = 0;
    public float childCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectItem();
    }

    // Update is called once per frame
    void Update()
    {
        int previousSelectedItem = selectedItem;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if (selectedItem >= transform.childCount - 1)
                selectedItem = 0;
            else
                selectedItem++;
        }

        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if (selectedItem <= 0)
                selectedItem = transform.childCount - 1;
            else
                selectedItem--;
        }

        if (previousSelectedItem != selectedItem)
        {
            SelectItem();
        }

        if (transform.childCount > 1)
        {
            SelectItem();
        }
    }

    private void SelectItem()
    {
        int i = 0;
        foreach (Transform item in transform)
        {
            PickupController equipper = item.GetComponent<PickupController>();

            if (i == selectedItem)
            {
                item.gameObject.SetActive(true);
            }
            else
            {
                item.gameObject.SetActive(false);
            }

            i++;
        }
    }
}
