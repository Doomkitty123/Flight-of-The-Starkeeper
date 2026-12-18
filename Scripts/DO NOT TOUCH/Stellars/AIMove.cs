using UnityEngine;

public class AIMove : MonoBehaviour
{
    //declare varibale for AISpawner manager script
    private AISpawner m_AIManager;

    //declare variables for moving and turning
    private bool m_hasTarget = false; 
    private bool m_isTurning;

    //variable for the current waypoint
    private Vector3 m_wayPoint;
    private Vector3 m_lastWaypoint = new Vector3 (0f, 0f, 0f);

    //animation values
    //private Animator m_animator;
    private float m_speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get the AISpawner from its parent
        m_AIManager = transform.parent.GetComponentInParent<AISpawner>();
        //m_animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        //if we have not found a way point we need to move there
        if (!m_hasTarget)
        {
            m_hasTarget = CanFindTarget();
        }
        else
        {
            //make sure we rotate the NPC to face its waypoint
            RotateNPC(m_wayPoint, m_speed);
            //move the NPC in a straight line toward the waypoint
            transform.position = Vector3.MoveTowards(transform.position, m_wayPoint, m_speed * Time.deltaTime);
        }

        //if NPC reaches waypoint reset target
        if(transform.position == m_wayPoint)
        {
            m_hasTarget = false;
        }
    }

    bool CanFindTarget (float start = 1f, float end = 7f)
    {
        m_wayPoint = m_AIManager.RandomWaypoint();
        //make sure we don't set the same waypoint twice
        if(m_lastWaypoint == m_wayPoint)
        {
            //get a new waypoint
            m_wayPoint = m_AIManager.RandomWaypoint();
            return false;
        }
        else
        {
            //set the new waypoint as the last waypoint
            m_lastWaypoint = m_wayPoint;
            //get random speed for movement and animation
            m_speed = Random.Range(start, end);
            //m_animator.speed = m_speed;
            //set bool to true to say we found a WP
            return true;
        }
    }

    //rotate the NPC to face new waypoing
    void RotateNPC(Vector3 waypoint, float currentSpeed)
    {
        //get random speed for the turn
        float turnSpeed = currentSpeed * Random.Range(1f, 3f);

        //get new direction to look at for target
        Vector3 LookAt = waypoint = this.transform.position;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(LookAt), turnSpeed * Time.deltaTime);
    }
}
