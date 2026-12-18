using UnityEngine;

public class UnderWaterEffects : MonoBehaviour
{
    [SerializeField] GameObject waterFx;

    private void Start()
    {
        RenderSettings.fog = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        waterFx.gameObject.SetActive(true);
        RenderSettings.fog = true;
    }

    private void OnTriggerExit(Collider other)
    {
        waterFx.gameObject.SetActive(false);
        RenderSettings.fog = false;
    }
}
