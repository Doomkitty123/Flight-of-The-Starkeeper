using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Rabibit : MonoBehaviour
{
    public float bunnyVel;
    public float bunnyDist;

    [Header("Active State")]
    public bool sitting;
    public bool iAmTooFar;
    public bool submerged;
    public bool following;
    public bool playing;
    public bool chasing;
    public bool riding;
    public bool eating;
    public bool retrieving;
    public bool going;
    public bool iHaveFood;
    public bool returning;
    public bool rescuing;
    public bool walking;
    public bool idle;
    public bool iSeeTarget;
    public Transform target;
    public bool iAmSeen;

    [Header("References")]
    public float followDistance;
    public float stoppingDistance;
    public NavMeshAgent agent;
    public float offsetAmount;
    public float aiDistance;
    public Transform playerPrefab;
    public PlayerSwitch ps;
    public GameObject researcher;
    public GameObject diver;
    public Transform player;
    public Transform playerObj;
    public Vector3 playerDir;
    public PlayerMovement pm;
    public Rigidbody pRb;
    private Animator bAnimator;
    private Rigidbody rRb;

    public float interactDis;

    public LayerMask obstacleMask;
    public LayerMask targetMask;

    private Lookcheck lookCr;

    //following
    [Header("Follow")]
    public float followMultiplier;
    public float maxFollowDis;
    public float minFollowDis;
    public float followTime;

    //playing

    //chasing
    [Header("Chase")]
    public float chaseSpeed;
    public float minChaseTime;
    public float maxChaseTime;
    public float chaseRange;
    public List<Transform> visibleTargets = new List<Transform>();


    //riding
    [Header("Riding")]
    public Transform bunHolder;
    public Transform bunRelease;
    Collider bunCollider;

    //eating
    [Header("Eating")]
    public Transform targetFood;
    public List<Transform> nearbyFood = new List<Transform>();
    public LayerMask foodMask;
    public bool iCanEat;
    public bool foodIsReady;
    public bool ate;
    public float eatTime;
    public float foodDis;

    //retrieving
    [Header("Retrieving")]
    public bool Psurfaced;
    public bool inRange;
    public bool meat;
    public bool herb;
    public bool kibble;
    public Transform idleRetrievePosition;
    public Transform foodContainer;
    public Transform herbContainer;
    public Transform meatContainer;
    public Transform kibbleContainer;
    public GameObject meatFood;
    public GameObject kibbleFood;
    public GameObject herbFood;
    GameObject myFood;
    BoxCollider foodColl;
    Rigidbody foodRb;
    public Transform itemHolder;

    //rescuing
    [Header("Rescuing")]
    public Transform respawnPoint;

    //walking
    [Header("Walking")]
    public float walkSpeed;
    public float arrivalTimeout;
    public bool arrived;
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    [Header("Idle")]
    //idle
    public float minIdleTime;
    public float maxIdleTime;
    float idleTime;

    float subStopDis = 2;
    float subMinFollowDis = 3;
    float startMinFollowDis;
    public float surfaceSpeedChangeFactor = 2;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        bunCollider = GetComponent<Collider>();
        rRb = GetComponent<Rigidbody>();

        bAnimator = GetComponentInChildren<Animator>();

        playerPrefab = GameObject.Find("PlayerPrefab").GetComponent<Transform>();
        ps = playerPrefab.GetComponent<PlayerSwitch>();
        researcher = GameObject.Find("Researcher");
        diver = GameObject.Find("Diver");

        //diver
        Transform dPLayer = player = diver.transform.GetChild(2);
        Transform dObj = dPLayer.transform.GetChild(0);


        if (ps.diverActive)
        {
            player = diver.transform.GetChild(2);
            playerObj = player.transform.GetChild(0);
            pm = diver.GetComponentInChildren<PlayerMovement>();    
            pRb = player.GetComponent<Rigidbody>();
        }

        if (ps.researcherActive)
        {
            player = researcher.transform.GetChild(2);
            playerObj = player.transform.GetChild(0);
            pm = researcher.GetComponentInChildren<PlayerMovement>();
            pRb = player.GetComponent<Rigidbody>();
        }

        walking = true;
        iHaveFood = false;
        inRange = false;
        foodIsReady = false;
        ate = false;

        lookCr = GetComponent<Lookcheck>();

        iAmSeen = lookCr.iAmLookedAt;

        //get bun holders
        bunHolder = dObj.GetChild(9);
        bunRelease = dObj.GetChild(10);

        //food containers
        herbContainer = GameObject.Find("VegCont").transform;
        meatContainer = GameObject.Find("MeatCont").transform;
        kibbleContainer = GameObject.Find("KibCont").transform;

        //rescue point
        respawnPoint = GameObject.Find("Playercheck").transform;

        //item holder
        itemHolder = GameObject.Find("dItemHolder").transform;

        //IRP
        idleRetrievePosition = respawnPoint.GetChild(0);

        startMinFollowDis = minFollowDis;
    }

    // Update is called once per frame
    void Update()
    {
        bunnyVel = agent.velocity.magnitude;
        bunnyDist = Vector3.Distance(agent.destination, transform.position);

        if (agent.velocity.magnitude <= 0.1 && !retrieving)
        {
            bAnimator.SetTrigger("Idle");
            bAnimator.ResetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
        }
        else if(!retrieving)
        {
            bAnimator.ResetTrigger("Idle");

            if (walking)
            {
                bAnimator.SetTrigger("Walk-Swim");
            }
            else if (following)
            {
                bAnimator.SetTrigger("Following");
            }
            else if (chasing)
            {
                bAnimator.SetTrigger("Chasing");
            }
            else
            {
                bAnimator.SetTrigger("Idle");
            }
        }

        playerDir = (playerObj.position + transform.position).normalized;

        aiDistance = Vector3.Distance(playerObj.position, transform.position);

        iAmSeen = lookCr.iAmLookedAt;

        if (idle || sitting)
        {
            Idle();
        }

        if (targetFood != null)
        {
            foodDis = Vector3.Distance(targetFood.position, transform.position);
        }

        if (aiDistance >= maxFollowDis && !sitting)
        {
            iAmTooFar = true;
        }

        if (aiDistance <= minFollowDis || sitting)
        {
            iAmTooFar = false;
        }

        if (retrieving)
        {
            Retrieve();
            walking = false;
            idle = false;
            chasing = false;
            following = false;
            agent.stoppingDistance = 0;
        }

        iSeeTarget = Physics.CheckSphere(transform.position, chaseRange, targetMask);

        if (following && !sitting) //|| pRb.linearVelocity.magnitude >= pm.moveSpeed && !chasing && !going && !returning && !retrieving
        {
            Follow();

            agent.stoppingDistance = followDistance;

            bAnimator.SetTrigger("Following");

            if (bunnyDist < agent.stoppingDistance) bAnimator.ResetTrigger("Following");
        }
        else
        {
            StopCoroutine(nameof(FollowRoutine));
            bAnimator.ResetTrigger("Following");

            if (!retrieving)
            {
                walking = true;
                StopCoroutine(nameof(WalkRoutine));
                StartCoroutine(nameof(WalkRoutine));
                bAnimator.SetTrigger("Walk-Swim");

                agent.stoppingDistance = stoppingDistance;
            }
        }

        if (walking && !sitting)
        {
            Walking();
            bAnimator.ResetTrigger("Idle");
            bAnimator.ResetTrigger("Following");
            bAnimator.SetTrigger("Walk-Swim");
        }

        if (chasing && !sitting)
        {
            Chase();

            bAnimator.ResetTrigger("Chasing");
        }

        if (eating)
        {
            Eat();
        }

        if (riding)
        {
            Ride();

            walking = false;
            following = false;
            chasing = false;
            eating = false;
            retrieving = false;
        }

        if(going || returning)
        {
            walking = false;
            idle = false;
            chasing = false;
            following = false;
            retrieving = false;
        }

        if (meat)
        {
            RMeat();
        }

        if (herb)
        {
            RVeg();
        }

        if (kibble)
        {
            RKib();
        }

        if(iHaveFood)
        {
            returning = true;
        }
        else
        {
            returning = false;
        }

        if (returning)
        {
            Return();
        }

        if (submerged)
        {
            if(agent.baseOffset != offsetAmount) agent.baseOffset = Mathf.Lerp(agent.baseOffset, offsetAmount, Time.deltaTime * surfaceSpeedChangeFactor);
            bAnimator.SetBool("Submerged", true);
            bAnimator.speed = 1f;
            if(!retrieving) agent.stoppingDistance = subStopDis;
            minFollowDis = subMinFollowDis;
        }
        else
        {
            if(agent.baseOffset > 0f) agent.baseOffset = Mathf.Lerp(agent.baseOffset, 0f, Time.deltaTime * surfaceSpeedChangeFactor);
            bAnimator.SetBool("Submerged", false);
            minFollowDis = startMinFollowDis;
        }
    }
    void FixedUpdate()
    {
        CheckForTargets();
        CheckForFood();
    }

    //idle
    private void Idle()
    {
        walking = false;

        agent.SetDestination(transform.position);
        agent.speed = 0;

        idle = false;
        arrived = false;

        //into follow
        if (iAmTooFar || following)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }

        if (Psurfaced)
        {
            retrieving = true;
            sitting = false;
            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
        else
        {
            retrieving = false;
        }
    }
   IEnumerator StayIdle()
    {
        walking = false;

        idleTime = Random.Range(minIdleTime, maxIdleTime);
        agent.SetDestination(transform.position);
        agent.speed = 0;

        yield return new WaitForSeconds(idleTime);

        idle = false;
        arrived = false;
        //into follow
        if (iAmTooFar || following)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
        //into idle
        else
        {
            walking = true;

            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }

        if (Psurfaced)
        {
            retrieving = true;
            sitting = false;
            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
        else
        {
            retrieving = false;
        }

        //into eating
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            eating = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
    }

    //walking/swimming
    private void Walking()
    {
        agent.speed = walkSpeed;

        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 DistanceToWalkPoint = transform.position - walkPoint;

        if (!arrived)
        {
            bAnimator.SetTrigger("Walk-Swim");
        }

        //idle
        if (DistanceToWalkPoint.magnitude <= agent.stoppingDistance && !iAmTooFar)
        {
            arrived = true;

            walkPointSet = false;
            walking = false;

            idle = true;
            StopCoroutine(nameof(StayIdle));
            StartCoroutine(nameof(StayIdle));

            agent.speed = 0;

            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
        //into follow if too far and not chasing
        else if (!chasing && iAmTooFar)
        {
            arrived = false;

            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }

        //following
        if (iAmTooFar && !chasing)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }

        //chasing
        if(target != null)
        {
            if (!iAmTooFar && iSeeTarget)
            {
                idle = false;
                StopCoroutine(nameof(StayIdle));

                walking = false;
                StopCoroutine(nameof(WalkRoutine));
                walkPointSet = false;

                chasing = true;
                StopCoroutine(nameof(ChaseRoutine));
                StartCoroutine(nameof(ChaseRoutine));

                bAnimator.ResetTrigger("Walk-Swim");
                bAnimator.SetTrigger("Chasing");
            }
        }
        
        // eating
        if(!iAmTooFar && iCanEat && targetFood != null && foodIsReady)
        {
            idle = false;
            StopCoroutine(nameof(StayIdle));

            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            eating = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }

        //retrieving
        if (Psurfaced)
        {
            retrieving = true;
            sitting = false;
            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;
            bAnimator.speed = 1;
        }
        else
        {
            retrieving = false;
        }
    }
    private void SearchWalkPoint()
    {
        //calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        if (Physics.Raycast(walkPoint, -transform.up, 1f, obstacleMask))
            walkPointSet = true;
    }
    private IEnumerator WalkRoutine()
    {
        yield return new WaitForSeconds(arrivalTimeout);

        bAnimator.ResetTrigger("Walk-Swim");

        if (!arrived)
        {
            walkPointSet = false;
        }
    }

    //following
    private void Follow()
    {
        walking = false;

        //speed control
        if (bAnimator.speed >= 2)
        {
            bAnimator.speed = 1.5f;
        }
        else if (bAnimator.speed <= 0.01)
        {
            bAnimator.speed = 1f;
        }
        else
        {
            bAnimator.speed = (pm.moveSpeed * followMultiplier) / bAnimator.speed;
        }

        if (aiDistance >= maxFollowDis)
        {
            agent.speed = pm.moveSpeed * followMultiplier;
        }
        else if(aiDistance < minFollowDis)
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

        //retriving
        if (Psurfaced)
        {
            retrieving = true;
            sitting = false;
            following = false;
            StopCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
        else
        {
            retrieving = false;
        }

        //eating
        if (!iAmTooFar && iCanEat && targetFood != null && foodIsReady)
        {
            following = false;
            StopCoroutine(nameof(FollowRoutine));

            idle = false;
            StopCoroutine(nameof(StayIdle));

            walking = false;
            StopCoroutine(nameof(WalkRoutine));
            walkPointSet = false;

            eating = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.speed = 1;
        }
    }
    private IEnumerator FollowRoutine()
    {
        yield return new WaitForSeconds(followTime);

        bAnimator.speed = 1;

        if(iAmTooFar)
        {
            following = true;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
        else
        {
            following = false;

            walking = true;
            walkPointSet = false;
            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }

    //chasing
    private void Chase()
    {
        agent.SetDestination(target.position);
        agent.speed = chaseSpeed;

        if (Psurfaced)
        {
            retrieving = true;
            sitting = false;
            chasing = false;
            StopCoroutine(nameof(ChaseRoutine));
            StopChase();
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.SetTrigger("Chasing");
        }
        else
        {
            retrieving = false;
        }
    }
    IEnumerator ChaseRoutine()
    {
        yield return new WaitForSeconds(Random.Range(minChaseTime, maxChaseTime));

        walkPointSet = false;

        StopChase();            
    }
    public void StopChase()
    {
        chasing = false;
        StopCoroutine(nameof(ChaseRoutine));
        bAnimator.speed = 1;

        if (iAmTooFar)
        {
            following = true;
            walkPointSet = false;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
        else
        {
            walkPointSet = false;
            walking = true;
            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }

    //riding
    public void Ride()
    {
        StopAllCoroutines();

        riding = true;

        agent.enabled = false;

        //make Box Collider a trigger
        bunCollider.isTrigger = true;

        //make weapon a child of the camera and move it to default position
        transform.SetParent(bunHolder);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(Vector3.zero);

        bAnimator.SetTrigger("Riding");
        bAnimator.ResetTrigger("Walk-Swim");
        bAnimator.ResetTrigger("Chasing");

        bAnimator.speed = 1;
    }
    public void GetOff()
    {
        agent.enabled = true;
        riding = false;

        //make Rigidbody not kinematic and Box Collider not a trigger
        bunCollider.isTrigger = false;

        //set parent to null
        transform.SetParent(null);

        bAnimator.ResetTrigger("Riding");
        bAnimator.speed = 1;

        if (iAmTooFar)
        {
            following = true;
            walkPointSet = false;

            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
        else
        {
            walkPointSet = false;
            walking = true;
            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }

    //eating
    private void Eat()
    {
        bAnimator.speed = 1;

        agent.SetDestination(targetFood.position);

        if(foodDis <= interactDis && !ate)
        {
            ate = true;

            StopCoroutine(nameof(EatRoutine));
            StartCoroutine(nameof(EatRoutine));

            bAnimator.SetTrigger("Eating");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }
    private IEnumerator EatRoutine()
    {
        Debug.Log("eating...");

        yield return new WaitForSeconds(eatTime);

        Debug.Log("food eaten!");

        foodIsReady = false;
        eating = false;

        bAnimator.ResetTrigger("Eating");

        Invoke(nameof(DeleteFood), 0.01f);

        if (iAmTooFar)
        {
            walking = false;
            walkPointSet = false;
            StopCoroutine(nameof(WalkRoutine));

            following = true;
            StopCoroutine(nameof(FollowRoutine));
            StartCoroutine(nameof(FollowRoutine));

            bAnimator.SetTrigger("Following");
            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
        else
        {
            following = false;
            StopCoroutine(nameof(FollowRoutine));

            walkPointSet = false;
            walking = true;
            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }

        bAnimator.speed = 1;
    }
    private void DeleteFood()
    {
        Destroy(targetFood.gameObject);
        ate = false;
    }

    //retriving
    private void Retrieve()
    {
        walking = false;

        bAnimator.speed = 1;

        agent.SetDestination(idleRetrievePosition.position);

        if(bunnyDist <= agent.stoppingDistance + 0.5)
        {
            transform.LookAt(playerObj.position);

            bAnimator.ResetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
            bAnimator.SetTrigger("Idle");
        }

        if (!Psurfaced)
        {
            walking = true;

            StopCoroutine(nameof(WalkRoutine));
            StartCoroutine(nameof(WalkRoutine));

            retrieving = false;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }

    }
    public void RMeat()
    {
        bAnimator.speed = 1;

        agent.SetDestination(meatContainer.position);

        if (inRange && !iHaveFood)
        {
            iHaveFood = true;
            GameObject food = Instantiate(meatFood, foodContainer.transform);

            myFood = food;
            foodColl = myFood.GetComponent<BoxCollider>();
            foodColl.isTrigger = true;
            foodRb = myFood.GetComponent<Rigidbody>();
            foodRb.isKinematic = true;
            myFood.transform.localPosition = Vector3.zero;
            myFood.transform.localRotation = Quaternion.Euler(Vector3.zero);
            myFood.transform.localScale = Vector3.one;
        }
        else if (iHaveFood)
        {
            going = false;
            returning = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }
    public void RVeg()
    {
        bAnimator.speed = 1;

        agent.SetDestination(herbContainer.position);

        if (inRange && !iHaveFood)
        {
            iHaveFood = true;
            GameObject food = Instantiate(herbFood, foodContainer.transform);

            myFood = food;
            foodColl = myFood.GetComponent<BoxCollider>();
            foodColl.isTrigger = true;
            foodRb = myFood.GetComponent<Rigidbody>();
            foodRb.isKinematic = true;
            myFood.transform.localPosition = Vector3.zero;
            myFood.transform.localRotation = Quaternion.Euler(Vector3.zero);
            myFood.transform.localScale = Vector3.one;
        }
        else if (iHaveFood)
        {
            going = false;
            returning = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }
    public void RKib()
    {
        bAnimator.speed = 1;

        agent.SetDestination(kibbleContainer.position);

        if (inRange && !iHaveFood)
        {
            iHaveFood = true;
            GameObject food = Instantiate(kibbleFood, foodContainer.transform);

            myFood = food;
            foodColl = myFood.GetComponent<BoxCollider>();
            foodColl.isTrigger = true;
            foodRb = myFood.GetComponent<Rigidbody>();
            foodRb.isKinematic = true;
            myFood.transform.localPosition = Vector3.zero;
            myFood.transform.localRotation = Quaternion.Euler(Vector3.zero);
            myFood.transform.localScale = Vector3.one;
        }
        else if (iHaveFood)
        {
            going = false;
            returning = true;

            bAnimator.SetTrigger("Walk-Swim");
            bAnimator.ResetTrigger("Chasing");
        }
    }
    void Return()
    {
        bAnimator.speed = 1;

        meat = false;
        herb = false;
        kibble = false;
        inRange = false;

        agent.SetDestination(idleRetrievePosition.position);

        if(aiDistance <= interactDis)
        {
            GiveMyFood();
        }
    }
    void GiveMyFood()
    {
        bAnimator.speed = 1;

        PickupController fPc = myFood.GetComponent<PickupController>();

        fPc.PickUp();

        returning = false;
        retrieving = true;
        iHaveFood = false;
    }

    //rescuing
    public void Rescue()
    {
        player.transform.position = respawnPoint.transform.position;
        transform.position = idleRetrievePosition.position;

        bAnimator.speed = 1;
    }

    //commands
    public void CommandFollow()
    {
        bAnimator.speed = 1;

        StopAllCoroutines();

        sitting = false;

        following = true;

        StopCoroutine(nameof(FollowRoutine));
        StartCoroutine(nameof(FollowRoutine));

        idle = false;
        walking = false;
        chasing = false;

        StopCoroutine(nameof(WalkRoutine));
        walkPointSet = false;

        bAnimator.ResetTrigger("Walk-Swim");
        bAnimator.SetTrigger("Following");
        bAnimator.ResetTrigger("Chasing");
    }
    public void CommandSit()
    {
        bAnimator.speed = 1;

        StopAllCoroutines();

        sitting = true;

        arrived = true;

        walkPointSet = false;
        walking = false;
        chasing = false;
        following = false;

        idle = true;
        StopCoroutine(nameof(StayIdle));
        StartCoroutine(nameof(StayIdle));

        agent.speed = 0;

        bAnimator.ResetTrigger("Walk-Swim");
        bAnimator.ResetTrigger("Chasing");
    }

    //checks
    private void CheckForTargets()
    {
        visibleTargets.Clear();

        Collider[] targetsInRange = Physics.OverlapSphere(transform.position, chaseRange, targetMask);

        for (int i = 0; i < targetsInRange.Length; i++)
        {
            target = targetsInRange[i].transform;

            visibleTargets.Add(target);
        }
    }
    private void CheckForFood()
    {
        nearbyFood.Clear();

        Collider[] foodInRange = Physics.OverlapSphere(transform.position, chaseRange, foodMask);

        for (int i = 0;i < foodInRange.Length; i++)
        {
            Transform food = foodInRange[i].transform;

            if (food.CompareTag("Food"))
            {
                nearbyFood.Add(food);
            }
        }

        foreach(Transform f in nearbyFood)
        {
            if (f.TryGetComponent(out Food food))
            {
                if (food.herbivoreFood || food.kibble)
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

    //player switching
    public void SwitchPlayers()
    {
        bAnimator.speed = 1.0f;

        if (ps.diverActive)
        {
            player = diver.transform.GetChild(2);
            playerObj = player.transform.GetChild(0);
            pm = diver.GetComponentInChildren<PlayerMovement>();
            pRb = player.GetComponent<Rigidbody>();
        }

        if (ps.researcherActive)
        {
            player = researcher.transform.GetChild(2);
            playerObj = player.transform.GetChild(0);
            pm = researcher.GetComponentInChildren<PlayerMovement>();
            pRb = player.GetComponent<Rigidbody>();
        }
    }
}
