using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class RideableCreature : MonoBehaviour
{
    [Header("Creature Type")]
    public bool terrestrial;
    public bool aquatic;
    //public bool aerial;

    [Header("Movement")]
    //speed
    public float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float crouchSpeed;
    public float swimSpeed;
    public float fastSwimSpeed;
    public float slowSwimSpeed;
    //public float glideSpeed;
    //public float flySpeed;
    //public float fastFlySpeed;
    private float maxYSpeed;
    
    //drag
    public float groundDrag;
    public float waterDrag;
    //public float airDrag;

    //gravity
    private float dGravity;
    public float walkingGravity = -9.81f * 3;
    public float waterGravity = -0.5f;

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    private float startJumpCooldown;
    bool readyToJump;

    [Header("Crouching")]
    public float crouchYScale;
    private float startYScale;
    public bool crouching;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Ground Check")]
    public float creatureHeight;
    public LayerMask whatIsGround;
    public bool grounded;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;

    [Header("Swimming")]
    public bool swimming;
    private float waterJumpCooldown = 0f;
    public bool inWater;
    public bool submerged;

    //[Header("Flying")]

    [Header("Dashing")]
    public bool canDash;
    public bool dashing;
    public float dashForce;
    public float dashUpwardForce;
    public float dashDuration;
    public float dashCd;
    public float dashCdTimer;
    public KeyCode dashKey = KeyCode.R;
    public float dashSpeed;
    public float dashSpeedChangeFactor;
    //settingz
    public bool useCameraForward = true;
    public bool allowAllDirections = true;
    public bool disableGravity = false;
    public bool resetVel = true;
    public float maxDashYSpeed;
    public float dashFov;

    [Header("Generals")]
    public Transform orientation;
    public Transform creature;

    //momentum
    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;
    private MovementState lastState;
    private bool keepMomentum;

    //inputs
    float horizontalInput;
    float verticalInput;
    float jumpInput;

    //Vectors
    Vector3 walkDirection;
    Vector3 moveDirection;
    Vector3 swimDirection;
    //Vector3 flyDirection;

    //rigidbody
    Rigidbody rb;

    [Header("References")]
    public Transform creatureTpCam;
    public Transform creatureFpCam;
    public CamSwitch creatureCamScript;

    //state thingy
    public MovementState state;

    public enum MovementState
    {
        walking,
        sprinting,
        crouching,
        air,
        swimming,
        fastSwimming,
        slowSwimming,
        dashing//,
        //flying,
        //fastFlying,
        //hovering,
    }

    //start
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;

        startJumpCooldown = jumpCooldown;

        startYScale = transform.localScale.y;
    }

    //updates
    private void Update()
    {
        //ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, creatureHeight * 0.5f + 0.2f, whatIsGround);

        if (!inWater && !submerged)
        {
            swimming = false;
        }

        MyInput();
        SpeedControl();
        StateHandler();

        //handle drag
        if (grounded && !inWater && !dashing)
        {
            rb.linearDamping = groundDrag;
        }
        else if (inWater && !dashing)
        {
            rb.linearDamping = waterDrag;
        }
        else
        {
            rb.linearDamping = 0;
        }

        //manhandle gravity
        Physics.gravity = new Vector3(0, dGravity, 0);
    }
    private void FixedUpdate()
    {
        MoveCreature();
    }
    
    //input handler
    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        jumpInput = Input.GetAxisRaw("Jump");

        //affect jump if in water
        if (swimming)
        {
            jumpCooldown = waterJumpCooldown;
        }
        else
        {
            jumpCooldown = startJumpCooldown;
        }

        //when to jump
        if (Input.GetKey(jumpKey) && readyToJump && grounded || Input.GetKey(jumpKey) && swimming)
        {
            readyToJump = false;

            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }

        //start crouch
        if (Input.GetKeyDown(crouchKey) && !swimming && terrestrial || Input.GetKeyDown(crouchKey) && !swimming && terrestrial)
        {
            crouching = true;
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        //stop crouch
        if (Input.GetKeyUp(crouchKey) || swimming || !terrestrial)
        {
            crouching = false;
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }

        //dashe
        if(Input.GetKey(dashKey) && !crouching && canDash) Dash();
        if(dashCdTimer > 0) dashCdTimer -= Time.deltaTime;
    }

    //state handler
    private void StateHandler()
    {
        // mode - dashing
        if (dashing)
        {
            state = MovementState.dashing;
            desiredMoveSpeed = dashSpeed;
            speedChangeFactor = dashSpeedChangeFactor;
        }

        //Mode - Crouching
        else if (Input.GetKey(crouchKey) && !submerged && terrestrial)
        {
            state = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
        }

        //Mode - Sprinting
        else if (grounded && Input.GetKey(sprintKey) && !submerged && terrestrial)
        {
            state = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;
        }

        //mode - Walking
        else if (grounded && !crouching && !submerged)
        {
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        //Mode - Air
        else if (!grounded && !inWater)
        {
            state = MovementState.air;

            if(desiredMoveSpeed < sprintSpeed) 
                desiredMoveSpeed = walkSpeed;
            else 
                desiredMoveSpeed = sprintSpeed;
        }

        //Mode - Fast Swim
        else if (inWater && submerged && Input.GetKey(sprintKey) && aquatic)
        {
            state = MovementState.fastSwimming;
            desiredMoveSpeed = fastSwimSpeed;
        }

        //Mode - Slow Swim
        else if (inWater && submerged && Input.GetKey(crouchKey) && aquatic)
        {
            state = MovementState.slowSwimming;
            desiredMoveSpeed = slowSwimSpeed;
        }

        //Mode - Swimming
        else if (inWater && submerged)
        {
            swimming = true;

            state = MovementState.swimming;
            desiredMoveSpeed = swimSpeed;
        }

        bool desiredMoveSpeedHasChanged = desiredMoveSpeed != lastDesiredMoveSpeed;
        if(lastState == MovementState.dashing) keepMomentum = true;

        if (desiredMoveSpeedHasChanged)
        {
            if (keepMomentum)
            {
                StopAllCoroutines();
                StartCoroutine(SmoothlyLerpMoveSpeed());
            }
            else
            {
                StopAllCoroutines();
                moveSpeed = desiredMoveSpeed;
            }
        }

        lastDesiredMoveSpeed = desiredMoveSpeed;
        lastState = state;
    }

    //Movement
    private float speedChangeFactor;
    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        //smooth
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;

        float boostFactor = speedChangeFactor;

        while (time < difference)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);

            time += Time.deltaTime * boostFactor;

            yield return null;
        }

        moveSpeed = desiredMoveSpeed;
        speedChangeFactor = 1f;
        keepMomentum = false;
    }
    private void MoveCreature()
    {
        if (state == MovementState.dashing) return;

        //calculate walk direction
        walkDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        //calculate swim direction
        swimDirection = orientation.forward * verticalInput + orientation.right * horizontalInput + orientation.up * jumpInput;

        //switch gravity and direction calc if needed. 
        if (swimming)
        {
            dGravity = waterGravity;
            moveDirection = swimDirection;
        }
        else
        {
            dGravity = walkingGravity;
            moveDirection = walkDirection;
        }

        //on slope
        if (OnSlope() && !exitingSlope)
        {
            GetSlopeMoveDirection();
            rb.AddForce(20f * moveSpeed * Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized, ForceMode.Force);

            if (rb.linearVelocity.y > 0)
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
        }

        //on ground
        if (grounded)
            rb.AddForce(10f * moveSpeed * moveDirection.normalized, ForceMode.Force);

        //in air
        else if (!grounded)
            rb.AddForce(force: 10f * airMultiplier * moveSpeed * moveDirection.normalized, ForceMode.Force);

        //in water
        else if (swimming)
            rb.AddForce(10f * moveSpeed * moveDirection.normalized, ForceMode.Force);

        //turn gravity off while on slope
        rb.useGravity = !OnSlope();
    }

    //speed control
    private void SpeedControl()
    {
        //limiting speed on a slope
        if (OnSlope() && !exitingSlope)
        {
            if (rb.linearVelocity.magnitude > moveSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
        }

        //limiting speed on ground or in air or in water
        else
        {
            Vector3 flatvel = new(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            //limit velocity if needed
            if (flatvel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatvel.normalized * moveSpeed;
                rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
            }
        }

        //limit y vel
        if (maxYSpeed != 0 && rb.linearVelocity.y > maxYSpeed)
        {
            if(jumpInput > 0)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, maxYSpeed, rb.linearVelocity.y);
            }
            else if(jumpInput < 0)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -maxYSpeed, rb.linearVelocity.y);
            }
        }   
    }

    //jumping
    private void Jump()
    {
        exitingSlope = true;
        //reset y velocity 
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        //jump
        if (!swimming)
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }
        else
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Force);
        }
    }
    private void ResetJump()
    {
        readyToJump = true;

        exitingSlope = false;
    }

    //dashing
    Transform forwardT;
    private void Dash()
    {
        if (dashCdTimer > 0) return;
        else dashCdTimer = dashCd;

        if (swimming) useCameraForward = true;
        else useCameraForward = false;

        dashing = true;
        maxYSpeed = maxDashYSpeed;

        if (useCameraForward)
        {
            if (creatureCamScript.firstPerson)
            {
                forwardT = creatureFpCam;
            }
            else if (creatureCamScript.ThirdPerson)
            {
                forwardT = creatureTpCam;
            }
        }
        else
        {
            forwardT = orientation;
        }

        creatureCamScript.DoFOV(dashFov, 0.25f);

        Vector3 moveDirection = GetDirection(forwardT);

        Vector3 forceToApply = moveDirection * dashForce + orientation.up * dashUpwardForce;
        delayedForceToApply = forceToApply;

        if (disableGravity)
        {
            rb.useGravity = false;
        }

        Invoke(nameof(DelayedDashForce), 0.025f);

        Invoke(nameof(ResetDash), dashDuration);
    }
    private Vector3 delayedForceToApply;
    private void DelayedDashForce()
    {
        if(resetVel)
            rb.linearVelocity = Vector3.zero;

        rb.AddForce(delayedForceToApply, ForceMode.Impulse);
    }
    private void ResetDash()
    {
        dashing = false;
        maxYSpeed = 0;

        float oldFOV = creatureCamScript.defaultFOV;
        creatureCamScript.DoFOV(oldFOV, 0.25f);

        if (disableGravity)
            rb.useGravity = true;
    }
    private Vector3 GetDirection(Transform forwardT)
    {
        Vector3 direction = new Vector3();

        if (allowAllDirections)
            direction = forwardT.forward * verticalInput + forwardT.right * horizontalInput;
        else
            direction = forwardT.forward;

        if(verticalInput == 0 && horizontalInput == 0)
            direction = forwardT.forward;

        return direction.normalized;
    }

    //slope handling
    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, creatureHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;
    }
    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized;
    }

    //gizmos
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
    }
}
