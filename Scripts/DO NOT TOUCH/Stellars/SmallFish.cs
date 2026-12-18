using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class SmallFish : MonoBehaviour
{

    [Header("Active State")]
    public bool swimming;
    public bool idle;
    public bool running;
    public bool iAmBeingChased;
    public bool iAmSeen;


    //references
    [Header("References")]
    public NavMeshAgent agent;
    public LayerMask obstacleMask;
    public LayerMask predator;
    private Lookcheck lookCr;

    //walking
    [Header("Swimming")]
    public float swimSpeed;
    public float arrivalTimeout;
    public bool arrived;
    //Vector3 swimPoint;
    //bool swimPointSet;
    //public float swimPointRange;

    //declare varibale for AISpawner manager script
    private AISpawner m_AIManager;

    //declare variables for moving
    public bool m_hasTarget; 

    //variable for the current waypoint
    public Vector3 m_wayPoint;
    private Vector3 m_lastWaypoint = new Vector3 (0f, 0f, 0f);

    //distance
    public float walkDist;

    //animation values
    private Animator m_animator;

    [Header("Idle")]
    //idle
    public float minIdleTime;
    public float maxIdleTime;
    float idleTime;

    [Header("Run Away")]
    //run away
    public float runSpeed;
    public float runRange;
    public float playerScareSpeed;
    float aiDistance;
    public Transform chaser;
    public Transform radbit;
    public Transform player;
    public Transform shark;
    Rigidbody pRb;
    public Rabibit rs;
    float pDistance;
    public List<Transform> players = new List<Transform>();
    public List<Transform> radbits = new List<Transform>();
    public List<Transform> predators = new List<Transform>();
    Vector3 dirToPred;

    [Header("Hide")]
    public List<Transform> protectors = new List<Transform>();
    public bool isProtected;
    public float protectDis;
    public float protectorDist;
    public Transform closestProtector;
    public Transform currentProtector;
    Transform protPt1;
    Transform protPt2;
    Manta pScript;
    private float pVal;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        m_animator = GetComponentInChildren<Animator>();

        swimming = true;
        m_hasTarget = false;

        radbit = GameObject.Find("Radbibit").GetComponent<Transform>();
        player = GameObject.Find("Player(Diver)").GetComponent<Transform>();
        
        pRb = player.GetComponent<Rigidbody>();
        rs = radbit.GetComponent<Rabibit>();

        //get the AISpawner
        m_AIManager = GameObject.Find("Tank").GetComponent<AISpawner>();
        
        //get the animator
        //m_animator = GetComponent<Animator>();

        lookCr = GetComponent<Lookcheck>();

        iAmSeen = lookCr.iAmLookedAt;
    }

    //updates
    void Update()
    {
        if(chaser != null)
        {
            aiDistance = Vector3.Distance(transform.position, chaser.position);

            dirToPred = (chaser.position - transform.position).normalized;
            dirToPred = Quaternion.AngleAxis(Random.Range(0, 145), Vector3.up) * dirToPred;
        }

        if (currentProtector !=null)
        {
            protectorDist = Vector3.Distance(transform.position, currentProtector.position);
        }

        pDistance = Vector3.Distance(transform.position, player.position);

        iAmSeen = lookCr.iAmLookedAt;

        if (swimming)
        {
            Swimming();
        }
        if (running)
        {
            RunAway();
        }
    }
    void FixedUpdate()
    {
        CheckForPredators();
    }

    //waypoint finder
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
            
            //set animator speed
            //m_animator.speed = m_speed;

            //set bool to true to say we found a WP
            return true;
        }
    }

    //idle
    IEnumerator StayIdle()
    {
        idleTime = Random.Range(minIdleTime, maxIdleTime);
        agent.SetDestination(transform.position);

        if (iAmBeingChased && aiDistance <= runRange)
        {
            swimming = false;
            StopCoroutine(nameof(SwimRoutine));

            running = true;
            StopCoroutine(nameof(RunRoutine));
            StartCoroutine(nameof(RunRoutine));

            idle = false;

            m_animator.ResetTrigger("Idle");
            m_animator.ResetTrigger("Swim");
            m_animator.SetTrigger("Run");
        }
        
        yield return new WaitForSeconds(idleTime);

        swimming = true;

        StopCoroutine(nameof(SwimRoutine));
        StartCoroutine(nameof(SwimRoutine));
        
        idle = false;

        m_animator.ResetTrigger("Idle");
        m_animator.SetTrigger("Swim");
        m_animator.ResetTrigger("Run");
    }

    //swimming
    private void Swimming()
    {
        agent.speed = swimSpeed;

        //if we have not found a way point we need to move there
        if (!m_hasTarget)
        {
            m_hasTarget = CanFindTarget();
        }

        //if (!swimPointSet) SearchSwimPoint();

        if (m_hasTarget)
        {
            agent.SetDestination(m_wayPoint);
        }

        Vector3 DistanceToWalkPoint = transform.position - m_wayPoint;
        walkDist = DistanceToWalkPoint.magnitude;

        //into idle
        if (DistanceToWalkPoint.magnitude <= agent.stoppingDistance)
        {
            arrived = true;

            swimming = false;

            idle = true;
            StopCoroutine(nameof(StayIdle));
            StartCoroutine(nameof(StayIdle));

            agent.speed = 0;

            m_animator.SetTrigger("Idle");
            m_animator.ResetTrigger("Swim");
            m_animator.ResetTrigger("Run");
        }
        else
        {
            arrived = false;
        }

        //if NPC reaches waypoint reset target
        if(arrived)
        {
            m_hasTarget = false;
        }

        //run away if needed
        if(iAmBeingChased && aiDistance <= runRange || iAmBeingChased && pDistance <= runRange && pRb.linearVelocity.magnitude >= playerScareSpeed)
        {
            swimming = false;
            StopCoroutine(nameof(SwimRoutine));

            if (closestProtector != null)
            {
                SetProtector();
            }
            running = true;
            StopCoroutine(nameof(RunRoutine));
            StartCoroutine(nameof(RunRoutine));

            m_animator.ResetTrigger("Idle");
            m_animator.ResetTrigger("Swim");
            m_animator.SetTrigger("Run");
        }
    }
    private IEnumerator SwimRoutine()
    {
        yield return new WaitForSeconds(arrivalTimeout);

        //if NPC has not reacheds waypoint reset target
        if (!arrived)
        {
            m_hasTarget = false;

            if (!idle)
            {
                swimming = true;

                StopCoroutine(nameof(SwimRoutine));
                StartCoroutine(nameof(SwimRoutine));

                m_animator.ResetTrigger("Idle");
                m_animator.SetTrigger("Swim");
                m_animator.ResetTrigger("Run");
            }
        }
    }

    //running
    private void RunAway()
    {
        agent.speed = runSpeed;

        if(protectors.Count >= 1 && currentProtector != null && !pScript.tamed)
        {
            if(pVal >= 1)
            {
                agent.SetDestination(protPt2.position);
            }
            else if ( pVal < 1)
            {
                agent.SetDestination(protPt1.position);
            }
        }
        else
        {
            agent.SetDestination(transform.position - (dirToPred * runRange));
        }

        if(protectorDist <= protectDis)
        {
            isProtected = true;
        }
        else
        {
            isProtected = false;
        }
    }
    private IEnumerator RunRoutine()
    {
        float runTime = Random.Range(minIdleTime, maxIdleTime);

        yield return new WaitForSeconds(runTime);

        m_hasTarget = false;

        StopRun();

    }
    private void StopRun()
    {
        running = false;
        StopCoroutine(nameof(RunRoutine));

        if (!iAmBeingChased)
        {
            swimming = true;
            StopCoroutine(nameof(SwimRoutine));
            StartCoroutine(nameof(SwimRoutine));

            m_animator.ResetTrigger("Idle");
            m_animator.SetTrigger("Swim");
            m_animator.ResetTrigger("Run");
        }
        else
        {
            if(closestProtector != null)
            {
                SetProtector();
            }
            running = true;
            StopCoroutine(nameof(RunRoutine));
            StartCoroutine(nameof(RunRoutine));

            m_animator.ResetTrigger("Idle");
            m_animator.ResetTrigger("Swim");
            m_animator.SetTrigger("Run");
        }
    }

    //checks
    private void CheckForPredators()
    {
        predators.Clear();
        radbits.Clear();
        players.Clear();
        protectors.Clear();

        Collider[] targetsInRange = Physics.OverlapSphere(transform.position, runRange, predator);

        for (int i = 0; i < targetsInRange.Length; i++)
        {
            predators.Add(targetsInRange[i].transform);

            if (targetsInRange[i].CompareTag("Radbit"))
            {
                radbits.Add(targetsInRange[i].transform);
            }

            if (targetsInRange[i].CompareTag("Player"))
            {
                players.Add(targetsInRange[i].transform);
            }

            if (targetsInRange[i].CompareTag("Manta"))
            {
                protectors.Add(targetsInRange[i].transform);
            }

            foreach (Transform radbit in radbits)
            {
                if (rs.chasing)
                {
                   iAmBeingChased = true;

                   chaser = radbit;
                }
                else if (pRb.linearVelocity.magnitude !>= playerScareSpeed)
                {
                    iAmBeingChased = false;

                    chaser = targetsInRange[i].transform;
                }
            }

            foreach(Transform player in players)
            {
                if (pDistance <= runRange && pRb.linearVelocity.magnitude >= playerScareSpeed)
                {
                    iAmBeingChased = true;

                    if (!rs.chasing)
                    {
                        chaser = player;
                    }
                    else
                    {
                        chaser = radbit;
                    }
                }
                else if (!rs.chasing)
                {
                    iAmBeingChased = false;

                    chaser = targetsInRange[i].transform;
                }
            }

            closestProtector = GetClosestProtector(protectors, transform);

            foreach (Transform pred in predators)
            {
                if (pred.TryGetComponent(out Shark s))
                {
                    shark = pred;

                    if (s.chasing)
                    {
                        iAmBeingChased = true;

                        chaser = shark;
                    }
                }
            }
        }
    }
    Transform GetClosestProtector(List<Transform> targList, Transform fromThis)
    {
        Transform closestProt = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = fromThis.position;

        foreach (Transform protector in targList)
        {
            Vector3 directionToTarget = protector.position - currentPosition;
            float dSqrToTarget = directionToTarget.sqrMagnitude;

            if (dSqrToTarget < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToTarget;
                closestProt = protector;
            }
        }

        return closestProt;
    }
    void SetProtector()
    {
        currentProtector = closestProtector;

        pScript = currentProtector.GetComponent<Manta>();

        Transform protObj = currentProtector.GetChild(0);
        Transform hidePoints = protObj.GetChild(7);

        protPt1 = hidePoints.GetChild(0);
        protPt2 = hidePoints.GetChild(1);
        pVal = Random.Range(0, 2);
    }

    //gizmos
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        //Gizmos.DrawWireSphere( m_wayPoint,3f);
    }
}
