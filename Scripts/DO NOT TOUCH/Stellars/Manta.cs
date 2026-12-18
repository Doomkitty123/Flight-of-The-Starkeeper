using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Manta : MonoBehaviour
{
    public static bool aMantaIsTamed;

    [Header("Active State")]
    
    public bool oneTamed;
    public bool tamed;
    public bool sitting;
    public bool wandering;
    public bool swimming;
    public bool idle;
    public bool eating;
    public bool iAmSeen;
    public bool iAmBeingChased;
    public bool iAmTooFar;
    public bool following;
    public bool riding;

    //references
    [Header("References")]
    public NavMeshAgent agent;
    public LayerMask predator;
    private Lookcheck lookCr;
    public float followDistance;
    public float stoppingDistance;
    public float aiDistance;
    public Transform playerPrefab;
    public GameObject diver;
    public Transform player;
    public Transform playerObj;
    public Vector3 playerDir;
    public PlayerMovement pm;
    public Rigidbody pRb;
    public Collider pCollider;
    public Rabibit rb;


    //following
    [Header("Follow")]
    public float followMultiplier;
    public float maxFollowDis;
    public float minFollowDis;
    public float followTime;

    //walking
    [Header("Swimming")]
    public float swimSpeed;
    public float arrivalTimeout;
    public float arrivalDistance;
    public bool arrived;
    private AISpawner m_AIManager;
    public bool m_hasTarget = false;
    //variable for the current/last waypoint
    private Vector3 m_wayPoint;
    private Vector3 m_lastWaypoint = new Vector3(0f, 0f, 0f);

    //animation values
    //private Animator m_animator;
    //Vector3 swimPoint;
    //bool swimPointSet;
    //public float swimPointRange;


    [Header("Idle")]
    //idle
    public float minIdleTime;
    public float maxIdleTime;
    float idleTime;

    //Eating
    [Header("Eating")]
    public Transform targetFood;
    public List<Transform> nearbyFood = new List<Transform>();
    public LayerMask foodMask;
    public bool iCanEat;
    public bool foodIsReady;
    public bool ate;
    public float eatTime;
    public float foodDis;
    public float foodRange;
    public float interDis;

    //riding
    [Header("Riding")]
    public Transform pHolder;
    public Transform pRelease;
    public Collider aiCollider;
    public Collider rideCollider;
    public Rigidbody mtaRB;
    public Transform mtaObject;
    public Mount mantaMount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //disable mount script to prevent glitches
        mantaMount.enabled = false;
        
        //set manta stuff
        mtaObject = transform.GetChild(0);
        mtaRB = transform.GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        lookCr = mtaObject.GetComponentInChildren<Lookcheck>();

        swimming = true;
        m_hasTarget = false;
        foodIsReady = false;
        ate = false;

        iAmSeen = lookCr.iAmLookedAt;

        //get the AISpawner from its parent
        m_AIManager = GameObject.Find("Tank").GetComponent<AISpawner>();
        
        //get the animator
        //m_animator = GetComponent<Animator>();

        //knab player stuff
        playerPrefab = GameObject.Find("PlayerPrefab").GetComponent<Transform>();
        diver = GameObject.Find("Diver");
        player = diver.transform.GetChild(2);
        playerObj = player.transform.GetChild(0);
        pm = diver.GetComponentInChildren<PlayerMovement>();
        pRb = player.GetComponent<Rigidbody>();
        Transform pColl = playerObj.GetChild(0);
        pCollider = pColl.GetComponent<Collider>();

        //grab radbit
        GameObject Radbit = GameObject.Find("Radbibit");
        rb = Radbit.GetComponent<Rabibit>();
    }

    //updates
    void Update()
    {
        oneTamed = aMantaIsTamed;

        iAmSeen = lookCr.iAmLookedAt;

        aiDistance = Vector3.Distance(transform.position, playerObj.position);

        if (targetFood != null)
        {
            foodDis = Vector3.Distance(targetFood.position, transform.position);
        }

        if (aiDistance >= maxFollowDis && !sitting && !wandering)
        {
            iAmTooFar = true;
        }

        if (aiDistance <= minFollowDis || sitting || wandering)
        {
            iAmTooFar = false;
        }

        if (following && !sitting && !wandering && tamed || following && !aMantaIsTamed) //|| pRb.linearVelocity.magnitude >= pm.moveSpeed && !chasing && !going && !returning && !retrieving
        {
            Follow();

            agent.stoppingDistance = followDistance;
        }
        else
        {
            agent.stoppingDistance = stoppingDistance;
        }

        if (swimming && !sitting)
        {
            Swimming();
        }

        if (eating)
        {
            Eat();
        }

        if(wandering || sitting)
        {
            following = false; 
        }
    }
    void FixedUpdate()
    {
        CheckForFood();
    }

    //waypoint getter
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
        swimming = false;
        yield return new WaitForSeconds(idleTime);

        //into follow
        if (iAmTooFar && tamed && !wandering || iCanEat && !aMantaIsTamed)
        {
            idle = false;

            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));
        }
        else
        {
            idle = false;

            swimming = true;

            StopCoroutine(nameof(SwimRoutine));
            StartCoroutine(nameof(SwimRoutine));
        }

        //into eating
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady && !aMantaIsTamed || !iAmTooFar && iCanEat && targetFood != null && foodIsReady && tamed)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            eating = true;
        }
    }

    //swimming
    private void Swimming()
    {
        agent.speed = swimSpeed;

        //if we have not found a way point we need to get one
        if (!m_hasTarget)
        {
            m_hasTarget = CanFindTarget();
        }

        //if we have a waypoint selected, go there. 
        if (m_hasTarget)
        {
            agent.SetDestination(m_wayPoint);
        }

        //vector to keep track of how far manta is from its destination waypoint
        Vector3 DistanceToWalkPoint = transform.position - m_wayPoint;

        //Idle + check if arrived
        if (DistanceToWalkPoint.magnitude <= arrivalDistance || sitting && tamed)
        {
            arrived = true;

            m_hasTarget = false;
            swimming = false;

            idle = true;
            StopCoroutine(nameof(StayIdle));
            StartCoroutine(nameof(StayIdle));

            agent.speed = 0;
        }
        else
        {
            arrived = false;
        }

        //following
        if (iAmTooFar && tamed && !wandering || iCanEat && !aMantaIsTamed)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;
        }

        //if NPC reaches waypoint reset target
        if (arrived)
        {
            m_hasTarget = false;
        }

        //Eating
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady && !aMantaIsTamed || !iAmTooFar && iCanEat && targetFood != null && foodIsReady && tamed)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            eating = true;
        }
    }
    private IEnumerator SwimRoutine()
    {
        yield return new WaitForSeconds(arrivalTimeout);

        //if NPC has not reached waypoint reset target
        if (!arrived)
        {
            m_hasTarget = false;

            if (!idle)
            {
                swimming = true;

                StopCoroutine(nameof(SwimRoutine));
                StartCoroutine(nameof(SwimRoutine));
            }
        }
    }

    //eating
    private void Eat()
    {
        agent.SetDestination(targetFood.position);

        if (foodDis <= interDis && !ate)
        {
            ate = true;

            StopCoroutine(nameof(EatRoutine));
            StartCoroutine(nameof(EatRoutine));
        }
    }
    private IEnumerator EatRoutine()
    {
        Debug.Log("eating...");

        yield return new WaitForSeconds(eatTime);

        Debug.Log("food eaten!");

        foodIsReady = false;
        eating = false;

        if (!tamed && !aMantaIsTamed)
        {
            tamed = true;
            iAmBeingChased = false;
            aMantaIsTamed = true;
            mantaMount.enabled = true;
        }

        Invoke(nameof(DeleteFood), 0.01f);

        m_hasTarget = false;
        swimming = true;
        StopCoroutine(nameof(SwimRoutine));
        StartCoroutine(nameof(SwimRoutine));
    }
    private void DeleteFood()
    {
        Destroy(targetFood.gameObject);
        ate = false;
    }

    //following
    private void Follow()
    {
        swimming = false;

        //speed control
        if (aiDistance >= maxFollowDis)
        {
            agent.speed = pm.moveSpeed * followMultiplier;
        }
        else if (aiDistance < minFollowDis)
        {
            agent.speed = Mathf.Lerp(agent.speed, 3.5f, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.walking)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.walkSpeed * followMultiplier, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.sprinting)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.sprintSpeed * followMultiplier, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.crouching)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.crouchSpeed * followMultiplier, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.slowSwimming)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.slowSwimSpeed * followMultiplier, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.swimming)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.swimSpeed * followMultiplier, Time.deltaTime);
        }
        else if (pm.state == PlayerMovement.MovementState.fastSwimming)
        {
            agent.speed = Mathf.Lerp(agent.speed, pm.fastSwimSpeed * followMultiplier, Time.deltaTime);
        }
        else
        {
            agent.speed = pm.moveSpeed * followMultiplier;
        }

        //go to player
        agent.SetDestination(playerObj.position);

        //eating
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            eating = true;
        }
    }
    private IEnumerator FollowRoutine()
    {
        yield return new WaitForSeconds(followTime);

        iCanEat = false;

        if (iAmTooFar && tamed || iAmTooFar && iCanEat)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));
        }
        else
        {
            following = false;

            swimming = true;
            m_hasTarget = false;
            StopCoroutine(nameof(SwimRoutine));
            StartCoroutine(nameof(SwimRoutine));
        }
    }

    //riding
    public void Ride()
    {
        riding = true;

        rb.Ride();

        //swap cameras
        mantaMount.MountUp();

        //disable the agent
        agent.enabled = false;

        //make Box Collider a trigger
        pCollider.isTrigger = true;
        rideCollider.isTrigger = false;
        aiCollider.isTrigger = true;

        //do a rigidbody
        pRb.isKinematic = true;
        pRb.interpolation = RigidbodyInterpolation.None;
        pRb.collisionDetectionMode = CollisionDetectionMode.Discrete;
        mtaRB.isKinematic = false;
        mtaRB.mass = 1;

        //make player a child of the manta and move it to default position
        diver.transform.SetParent(pHolder);
        diver.transform.localPosition = Vector3.zero;
        player.transform.localPosition = Vector3.zero;
        playerObj.transform.localRotation = Quaternion.Euler(Vector3.zero);
        diver.transform.localRotation = Quaternion.Euler(Vector3.zero);

        //enable/disable scripts
        pm.enabled = false;
        mantaMount.enabled = true;
    }
    public void GetOff()
    {
        riding = false;

        rb.GetOff();

        mantaMount.Dismount();

        //enable the agent
        agent.enabled = true;

        //make Rigidbody not kinematic and Box Collider not a trigger
        pCollider.isTrigger = false;
        rideCollider.isTrigger = true;
        aiCollider.isTrigger = false;
        pRb.isKinematic = false;
        pRb.interpolation = RigidbodyInterpolation.Interpolate;
        pRb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        mtaRB.isKinematic = true;
        mtaRB.mass = 0;
        mtaObject.localRotation = Quaternion.Euler(Vector3.zero);

        //set parent to null
        diver.transform.SetParent(null);
        diver.transform.position = pRelease.position;
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation= Quaternion.Euler(Vector3.zero);


        //enable/disable scripts
        pm.enabled = true;
        mantaMount.enabled = false;

        if (iAmTooFar)
        {
            following = true;
            m_hasTarget = false;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));
        }
        else
        {
            m_hasTarget = false;
            swimming = true;
            StopCoroutine(nameof(SwimRoutine));
            StartCoroutine(nameof(SwimRoutine));
        }
    }

    //commands
    public void CommandFollow()
    {
        //StopAllCoroutines();

        sitting = false;
        wandering = false;
        following = true;

        StopCoroutine(nameof(FollowRoutine));
        StartCoroutine(nameof(FollowRoutine));

        idle = false;
        swimming = false;

        StopCoroutine(nameof(SwimRoutine));
        m_hasTarget = false;
    }
    public void CommandSit()
    {
        //StopAllCoroutines();

        sitting = true;
        wandering = false;
        swimming = false;
        following = false;


        arrived = true;

        m_hasTarget = false;

        idle = true;
        StopCoroutine(nameof(StayIdle));
        StartCoroutine(nameof(StayIdle));

        agent.speed = 0;
    }
    public void CommandWander()
    {
        //StopAllCoroutines();

        wandering = true;
        swimming = true;
        m_hasTarget = false;
        iCanEat = false;

        sitting = false;
        idle = false;
        following = false;

        StopCoroutine(nameof(SwimRoutine));
        StartCoroutine(nameof(SwimRoutine));
    }

    //checks
    private void CheckForFood()
    {
        nearbyFood.Clear();

        Collider[] foodInRange = Physics.OverlapSphere(transform.position, foodRange, foodMask);

        for (int i = 0; i < foodInRange.Length; i++)
        {
            Transform food = foodInRange[i].transform;

            if (food.CompareTag("Food"))
            {
                nearbyFood.Add(food);
            }
        }

        foreach (Transform f in nearbyFood)
        {
            if (f.TryGetComponent(out Food food))
            {
                if (food.carnivoreFood || food.kibble && tamed)
                {
                    targetFood = f;

                    iCanEat = true;
                }
                else
                {
                    iCanEat = false;
                }
            }
        }
    }
}