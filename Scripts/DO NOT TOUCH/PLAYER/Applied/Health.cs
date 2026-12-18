using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Health : MonoBehaviour
{
    public bool isPlayer;
    public float objectHealth;
    public float totalHealth;
    public TextMeshProUGUI healthDisplay;
    public GameObject obj;
    public GameObject radbit;

    public Transform respawnPoint;

    //public RectTransform healthBar;
    
    float xScale;
    float convertNum;

    private void Start()
    {
        objectHealth = totalHealth;

        //xScale = healthBar.localScale.x;

        convertNum = xScale / objectHealth;
    }

    // Update is called once per frame
    void Update()
    {
        //SetText
        //if (healthDisplay != null)
        //healthDisplay.SetText("Health: " + playerHealth);

        //healthbar
        //if(healthBar != null)
        //{
        //Vector3 scale = healthBar.localScale;
        //scale.x = convertNum * playerHealth;
        // healthBar.localScale = scale;
        //}

        if (objectHealth <= 0) Invoke(nameof(DeathEvent), 0.5f);

    }
    public void TakeDamage(int Damage)
    {
        objectHealth -= Damage;

        if (objectHealth <= 0) Invoke(nameof(DeathEvent), 0.5f);
    }

    private void DeathEvent()
    {
        if(isPlayer)
        {
            if(respawnPoint != null && radbit !=null)
            {
                Respawn();
            }
        }
        else
        {
            Invoke(nameof(DestroyObject), 0.5f);
        }
    }

    private void Respawn()
    {
        obj.transform.position = respawnPoint.transform.position;
        radbit.transform.position = respawnPoint.transform.position;

        objectHealth = totalHealth;
    }

    private void DestroyObject()
    {
        Destroy(obj);
        Debug.Log("object destroyed");
    }
}
