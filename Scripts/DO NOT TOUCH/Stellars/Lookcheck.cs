using UnityEngine;

public class Lookcheck : MonoBehaviour
{
    public bool iAmLookedAt;
    public LookCheck looker;
    public PlayerSwitch pSwitcher;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        iAmLookedAt = false;

        pSwitcher = GameObject.Find("PlayerPrefab").GetComponent<PlayerSwitch>();

        if (pSwitcher.diverActive)
        {
            looker = pSwitcher.dPlayer.GetComponent<LookCheck>();
        }
        else if (pSwitcher.researcherActive)
        {
            looker = pSwitcher.rPlayer.GetComponent<LookCheck>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (pSwitcher.diverActive)
        {
            looker = pSwitcher.dPlayer.GetComponent<LookCheck>();
        }
        else if (pSwitcher.researcherActive)
        {
            looker = pSwitcher.rPlayer.GetComponent<LookCheck>();
        }

        if( looker.activeStellar !=null )
        {
            if (looker.activeStellar == transform)
            {
                iAmLookedAt = true;
            }
            else
            {
                iAmLookedAt = false;
            }
        }
        else
        {
            iAmLookedAt = false;
        }
    }
}
