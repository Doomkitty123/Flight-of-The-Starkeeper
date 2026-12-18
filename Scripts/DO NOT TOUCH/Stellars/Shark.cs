using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements.Experimental;

public class Shark : MonoBehaviour
{
    public static bool aSharkIsTamed;
    public Transform closestTarget;
    public Transform currentTarget;
    public bool facingTarget;
    public bool detected;



    [Header("Active State")]

    public bool oneTamed;
    public bool tamed;
    public bool sitting;
    public bool wandering;
    public bool swimming;
    public bool idle;
    public bool chasing;
    public bool attacking;
    public bool charging;
    public bool eating;
    public bool iAmSeen;
    public bool iAmTooFar;
    public bool following;
    public bool riding;
    public bool iSeeTarget;

    //references
    [Header("References")]
    public NavMeshAgent agent;
    private Lookcheck lookCr;
    public float followDistance;
    public float stoppingDistance;
    public float aiDistance;
    public float playerDistance;
    public Transform playerPrefab;
    public GameObject diver;
    public Transform player;
    public Transform playerObj;
    public PlayerMovement pm;
    public Rigidbody pRb;
    public Collider pCollider;
    public Transform radbit;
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

    //chasing
    [Header("Chase")]
    public float chaseSpeed;
    public float minChaseTime;
    public float maxChaseTime;
    public float chaseRange;
    public List<Transform> visibleTargets = new List<Transform>();
    public LayerMask targetMask;
    public LayerMask obstacleMask;
    public bool ready2Hunt;
    public float huntCooldown;
    bool huntStopped;
    public float viewAngle = 60;

    //riding
    [Header("Riding")]
    public Transform pHolder;
    public Transform pRelease;
    public Collider aiCollider;
    public Collider rideCollider;
    public Rigidbody sRB;
    public Transform sObject;
    public Mount sharkMount;

    //attacking
    [Header("Attacking")]
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    public float attackRange;
    public int biteDamage;

    //charge attack
    [Header("Charge Attack")]
    public int chargeDamage;
    public float chargeTime;
    public float chargeCooldown;
    bool ready2Charge;
    bool alreadyHit;
    public float dashForce;
    public float dashUpwardForce;
    public float chargeRange;
    private float cTargVal;
    public LayerMask chargeMask;
    public List <Transform> chargeTargets = new List<Transform>();
    public Transform chargeTarget;
    private Vector3 chargeTargDir;
    public float chargeTargDist;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //disable mount script to prevent glitches
        sharkMount.enabled = false;

        //get the AISpawner from its parent
        m_AIManager = GameObject.Find("Tank").GetComponent<AISpawner>();
        
        //get the animator
        //m_animator = GetComponent<Animator>();

        //set shark stuff
        sObject = transform.GetChild(0);
        sRB = transform.GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        lookCr = sObject.GetComponentInChildren<Lookcheck>();

        swimming = true;
        m_hasTarget = false;
        foodIsReady = false;
        ate = false;

        iAmSeen = lookCr.iAmLookedAt;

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

        ready2Hunt = true;

        if (!tamed)
            ready2Charge = true;
        else
            ready2Charge = false;
    }

    //update funtions
    void Update()
    {
        oneTamed = aSharkIsTamed;

        iAmSeen = lookCr.iAmLookedAt;

        if(currentTarget != null)
        {
            aiDistance = Vector3.Distance(transform.position, currentTarget.position);
        }

        playerDistance = Vector3.Distance(transform.position, player.position);

        facingTarget = Physics.Raycast(transform.position, transform.forward, chargeTargDist, chargeMask);
    
        if (targetFood != null)
        {
            foodDis = Vector3.Distance(targetFood.position, transform.position);
        }

        if (playerDistance >= maxFollowDis && !sitting && !wandering)
        {
            iAmTooFar = true;
        }

        if (playerDistance <= minFollowDis || sitting || wandering)
        {
            iAmTooFar = false;
        }

        if (following && !sitting && !wandering && tamed || following && !aSharkIsTamed) //|| pRb.linearVelocity.magnitude >= pm.moveSpeed && !chasing && !going && !returning && !retrieving
        {
            Follow();

            agent.stoppingDistance = followDistance;
        }
        else
        {
            agent.stoppingDistance = stoppingDistance;
        }

        iSeeTarget = Physics.CheckSphere(transform.position, chaseRange, targetMask);

        if (swimming && !sitting && !following)
        {
            Swimming();
        }

        if (eating)
        {
            Eat();
        }

        if (chasing && !sitting && !wandering)
        {
            Chase();
        }

        if (wandering || sitting)
        {
            following = false;
        }

        if (charging)
        {
            Charge();
        }
    }
    void FixedUpdate()
    {
        CheckForFood();
        CheckForTargets();

        if (!tamed)
        {
            CheckChargeTargets();
        }
    }

    //waypoint finder
    bool CanFindTarget(float start = 1f, float end = 7f)
    {
        m_wayPoint = m_AIManager.RandomWaypoint();
        //make sure we don't set the same waypoint twice
        if (m_lastWaypoint == m_wayPoint)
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
        if (iAmTooFar && tamed && !wandering && !sitting || iCanEat && !aSharkIsTamed && iAmTooFar)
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
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady && !aSharkIsTamed || !iAmTooFar && iCanEat && targetFood != null && foodIsReady && tamed)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            eating = true;
        }

        idle = false;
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
        if (iAmTooFar && tamed && !wandering && !sitting && !chasing|| iCanEat && !aSharkIsTamed && !chasing)
        {
            following = true;
            chasing = false;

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
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady && !aSharkIsTamed || !iAmTooFar && iCanEat && targetFood != null && foodIsReady && tamed)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            eating = true;
        }

        //chasing
        if (closestTarget != null)
        {
            if ( iSeeTarget && ready2Hunt && !following && !charging && !idle || !iAmTooFar && tamed && !sitting && !wandering && !riding && ready2Hunt )
            {
                idle = false;
                StopCoroutine(nameof(StayIdle));

                swimming = false;
                StopCoroutine(nameof(SwimRoutine));
                m_hasTarget = false;

                SetTarget();
                chasing = true;
                StopCoroutine(nameof(ChaseRoutine));
                StartCoroutine(nameof(ChaseRoutine));

                if (ready2Hunt)
                {
                    ready2Hunt = false;
                    StartCoroutine(nameof(HuntCooldown));
                }
            }
        }

        //charging
        if(detected && !tamed && !chasing && !idle && ready2Charge && !iCanEat && !aSharkIsTamed)
        {
            //stops swimming
            swimming = false;
            StopCoroutine(nameof(SwimRoutine));
            m_hasTarget = false;

            //slows down to a stop
            agent.speed = Mathf.Lerp(agent.speed, 0f, Time.deltaTime);

            //select target
            SelectTarget();

            //begin charge routine
            charging = true;
            StopCoroutine(nameof(ChargeRoutine));
            StartCoroutine(nameof(ChargeRoutine));

            //start charge cooldown
            if (ready2Charge)
            {
                ready2Charge = false;
                StartCoroutine(nameof(ChargeCooldown));
            }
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

    //chasing
    private void Chase()
    {
        if(currentTarget != null)
        {
            agent.SetDestination(currentTarget.position);
        }
        else if(!huntStopped && currentTarget == null)
        {
            huntStopped = true;
            StopChase();
        }

        if (tamed)
        {
            agent.speed = chaseSpeed / 2;
        }
        else
        {
            agent.speed = chaseSpeed;
        }

        //into attacking
        if (aiDistance <= attackRange && !tamed)
        {
            AttackTarget();
        }
        else
        {
            attacking = false;
        }
    }
    IEnumerator ChaseRoutine()
    {
        if (tamed)
        {
            maxChaseTime = 5;
        }
        yield return new WaitForSeconds(Random.Range(minChaseTime, maxChaseTime));

        m_hasTarget = false;

        attacking = false;

        StopChase();
    }
    public void StopChase()
    {
        chasing = false;
        attacking = false;
        huntStopped = false;
        StopCoroutine(nameof(ChaseRoutine));
        m_hasTarget = false;


        if (!iSeeTarget || iCanEat && !aSharkIsTamed || tamed || !ready2Hunt)
        {

            if (iAmTooFar && tamed || iCanEat && !aSharkIsTamed)
            {
                following = true;
                chasing = false;

                StopCoroutine(nameof(FollowRoutine));
                StartCoroutine(nameof(FollowRoutine));

                swimming = false;
                StopCoroutine(nameof(SwimRoutine));
            }
            else
            {
                swimming = true;
                StopCoroutine(nameof(SwimRoutine));
                StartCoroutine(nameof(SwimRoutine));
            }
        }
        else if(ready2Hunt && !following)
        {
            SetTarget();
            chasing = true;
            StopCoroutine(nameof(ChaseRoutine));
            StartCoroutine(nameof(ChaseRoutine));

            ready2Hunt = false;
            StartCoroutine(nameof(HuntCooldown));
        }
    }
    private IEnumerator HuntCooldown()
    {
        yield return new WaitForSeconds(huntCooldown);

        ready2Hunt = true;
    }

    //attacking
    private void AttackTarget()
    {
        //Make sure enemy doesn't move
        agent.SetDestination(transform.position);

        transform.LookAt(currentTarget);

        attacking = true;

        if (!alreadyAttacked)
        {
            //Get component of target and call Take Damage
            if(currentTarget != null)
            {
                currentTarget.GetComponentInChildren<Health>().TakeDamage(biteDamage);
            }
            else
            {
                StopChase();
            }

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    //charging
    private void SelectTarget()
    {
        //select target
        cTargVal = Random.Range(0, 2);

        if (cTargVal <= 1 && chargeTargets.Count > 0)
        {
            chargeTarget = chargeTargets[1];
        }
        else if (cTargVal > 1 && chargeTargets.Count > 1)
        {
            chargeTarget = chargeTargets[2];
        }
        else StopCharge();
    }
    private void Charge()
    {
        //disable the agent
        agent.enabled = false;

        chargeTargDir = (chargeTarget.position - transform.position).normalized;
        chargeTargDist = Vector3.Distance(chargeTarget.position, transform.position);

        //aim for target
        if (!facingTarget)
        {
            transform.forward = Vector3.Slerp(transform.forward, chargeTargDir.normalized, Time.deltaTime * swimSpeed);
        }
        else if(facingTarget)
        {
            //disable gravity and prime rigidbody
            sRB.isKinematic = false;
            sRB.useGravity = false;
            sRB.mass = 1;

            //calculate charge
            Vector3 moveDirection = transform.forward;
            Vector3 forceToApply = moveDirection * dashForce + transform.up * dashUpwardForce;
            delayedForceToApply = forceToApply;

            //charge.
            Invoke(nameof(CHAAAAARRRGGEEE), 0.025f);
        }

        //damage the player if we hit them
        if(playerDistance <= chargeRange && !alreadyHit)
        {
            //Get component of target and call Take Damage
            player.GetComponentInChildren<Health>().TakeDamage(chargeDamage);

            alreadyHit = true;
        }
    }
    private Vector3 delayedForceToApply;
    private void CHAAAAARRRGGEEE()
    {
        sRB.linearVelocity = Vector3.zero;

        sRB.AddForce(delayedForceToApply, ForceMode.Impulse);
    }
    private IEnumerator ChargeRoutine()
    {
        yield return new WaitForSeconds(chargeTime);

        sRB.linearVelocity = Vector3.Lerp(sRB.linearVelocity, Vector3.zero, Time.deltaTime * dashForce/1.5f);

        StopCharge();

    }
    private void StopCharge()
    {
        charging = false;
        StopCoroutine(nameof(ChargeRoutine));

        //make sure we pick a new waypoint to swim to
        m_hasTarget = false;

        //re-enable gravity and reset rigidbody
        sRB.useGravity = true;
        sRB.mass = 0;
        sRB.isKinematic = true;

        //re-enable the agent
        agent.enabled = true;

        //reset damage
        alreadyHit = false;

        if (iCanEat && !aSharkIsTamed || tamed || !ready2Charge)
        {

            if (iAmTooFar && tamed || iCanEat && !aSharkIsTamed)
            {
                following = true;
                charging = false;

                StopCoroutine(nameof(FollowRoutine));
                StartCoroutine(nameof(FollowRoutine));

                swimming = false;
                StopCoroutine(nameof(SwimRoutine));
            }
            else
            {
                swimming = true;
                StopCoroutine(nameof(SwimRoutine));
                StartCoroutine(nameof(SwimRoutine));
            }
        }
        else if(ready2Charge && !following)
        {
            SelectTarget();
            charging = true;
            StopCoroutine(nameof(ChargeRoutine));
            StartCoroutine(nameof(ChargeRoutine));

            ready2Charge = false;
            StartCoroutine(nameof(ChargeCooldown));
        }
    }
    private IEnumerator ChargeCooldown()
    {
        yield return new WaitForSeconds(chargeCooldown);

        ready2Charge = true;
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

        if (!tamed && !aSharkIsTamed)
        {
            tamed = true;            
            aSharkIsTamed = true;
            StopChase();
            StopCharge();
            sharkMount.enabled = true;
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
        if (playerDistance >= maxFollowDis)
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

        if (iAmTooFar && tamed || iAmTooFar && iCanEat && !chasing)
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
        chasing = false;
        attacking = false;
        swimming = false;
        idle = false;
        following = false;

        rb.Ride();

        //swap cameras
        sharkMount.MountUp();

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
        sRB.isKinematic = false;
        sRB.mass = 1;

        //make player a child of the manta and move it to default position
        diver.transform.SetParent(pHolder);
        diver.transform.localPosition = Vector3.zero;
        player.transform.localPosition = Vector3.zero;
        playerObj.transform.localRotation = Quaternion.Euler(Vector3.zero);
        diver.transform.localRotation = Quaternion.Euler(Vector3.zero);

        //enable/disable scripts
        pm.enabled = false;
        sharkMount.enabled = true;
    }
    public void GetOff()
    {
        riding = false;

        rb.GetOff();

        sharkMount.Dismount();

        //enable the agent
        agent.enabled = true;

        //make Rigidbody not kinematic and Box Collider not a trigger
        pCollider.isTrigger = false;
        rideCollider.isTrigger = true;
        aiCollider.isTrigger = false;
        pRb.isKinematic = false;
        pRb.interpolation = RigidbodyInterpolation.Interpolate;
        pRb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        sRB.isKinematic = true;
        sRB.mass = 0;
        sObject.localRotation = Quaternion.Euler(Vector3.zero);

        //set parent to null
        diver.transform.SetParent(null);
        diver.transform.position = pRelease.position;
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.Euler(Vector3.zero);


        //enable/disable scripts
        pm.enabled = true;
        sharkMount.enabled = false;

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
        chasing = false;

        StopCoroutine(nameof(SwimRoutine));
        m_hasTarget = false;
    }
    public void CommandSit()
    {
        //StopAllCoroutines();

        sitting = true;
        wandering = false;
        swimming = false;
        chasing = false;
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
        chasing = false;

        StopCoroutine(nameof(SwimRoutine));
        StartCoroutine(nameof(SwimRoutine));
    }

    //checks
    private void CheckForTargets()
    {
        visibleTargets.Clear();
        Collider[] targetsInRange = Physics.OverlapSphere(transform.position, chaseRange, targetMask);

        for (int i = 0; i < targetsInRange.Length; i++)
        {
            Transform vTarget = targetsInRange[i].transform;
            Vector3 dirToTarget = (vTarget.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                float dstToTarget = Vector3.Distance(transform.position, vTarget.position);

                if (!Physics.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
                {
                    if (vTarget.TryGetComponent(out SmallFish smallFish))
                    {
                        if (smallFish.isProtected)
                        {
                            visibleTargets.Remove(vTarget);
                        }
                        else
                        {
                            visibleTargets.Add(vTarget);
                        }
                    }
                }
            }
        }

        closestTarget = GetClosestTarget(visibleTargets, gameObject.transform);
    }
    Transform GetClosestTarget (List<Transform> targList, Transform fromThis)
    {
        Transform closestTarg = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = fromThis.position;

        foreach (Transform target in targList)
        {
            Vector3 directionToTarget = target.position - currentPosition;
            float dSqrToTarget = directionToTarget.sqrMagnitude;

            if (dSqrToTarget < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToTarget;
                closestTarg = target;
            }
        }

        return closestTarg;
    }
    void SetTarget()
    {
        currentTarget = closestTarget;
    }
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
    private void CheckChargeTargets()
    {
        chargeTargets.Clear();
        Collider[] chargeTargsInRange = Physics.OverlapSphere(transform.position, chaseRange, chargeMask);

        for(int i = 0; i < chargeTargsInRange.Length; i++)
        {
            Transform cTarget = chargeTargsInRange[i].transform;
            Vector3 dirToTarget = (cTarget.position - transform.position).normalized;
            float dstToTarget = Vector3.Distance(transform.position, cTarget.position);

            if(!Physics.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
            {
                chargeTargets.Add(cTarget);
            }
        }

        if (chargeTargets.Contains(playerObj) || chargeTargets.Contains(radbit)) detected = true;
        else detected = false;
    }

    //gizmos
    void OnDrawGizmos()
    {
        //Gizmos.color = Color.green;

        //Gizmos.DrawWireSphere(transform.position, foodRange);

        //Gizmos.color = Color.yellow;

        //Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, chargeRange);
    }
}
