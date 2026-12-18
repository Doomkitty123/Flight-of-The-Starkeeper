using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private bool wPressed, aPressed, sPressed, dPressed;

    [Header("Movement")]
    public float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float crouchSpeed;
    public float swimSpeed;
    public float fastSwimSpeed;
    public float slowSwimSpeed;
    public float groundDrag;
    //public float dWeight;
    private float dGravity;
    //public float walkingWeight = 1f;
    public float walkingGravity = -9.81f * 3;
    private float maxYSpeed;
    private bool isMoving;

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    private float startJumpCooldown;
    private bool readyToJump;
    private bool isJumping;
    private bool isFalling;


    [Header("Crouching")]
    public bool crouching;
    public float crouchYScale;
    private float startYScale;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Ground Check")]
    private bool grounded;
    public float playerHeight;
    public LayerMask whatIsGround;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;

    [Header("Swimming")]
    public bool swimming;
    public float waterWeight = 0.01f;
    public float waterGravity = -0.5f;
    public float waterDrag;
    private float waterJumpCooldown = 0f;
    public bool inWater;
    public bool submerged;
    Vector3 swimDirection;

    [Header("Idle")]
    public bool idle;
    private bool isIdle;

    [Header("Idle Swim")]
    public bool idleSwim;

    [Header("Dodge")]
    public bool canDodge;
    public bool dodging;
    public float dodgeForce;
    public float dashUpwardForce;
    public float dodgeDuration;
    public float dodgeCd;
    public float dodgeCdTimer;
    public KeyCode dodgeKey = KeyCode.R;
    public float dodgeSpeed;
    public float dodgeSpeedChangeFactor;
    //settingz
    public bool useCameraForward = true;
    public bool allowAllDirections = true;
    public bool disableGravity = false;
    public bool resetVel = true;
    public float maxDodgeYSpeed;
    public float dodgeFov;

    [Header("Generals")]
    public Transform orientation;
    public Transform player;
    public Collider pCollider;

    //momentum
    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;
    private MovementState lastState;
    private bool keepMomentum;

    //inputs
    float horizontalInput;
    float verticalInput;
    float jumpInput;

    //vectors
    Vector3 walkDirection;
    Vector3 moveDirection;

    //rigidbody
    Rigidbody rb;

    [Header("References")]
    public Transform tpCam;
    public Transform fpCam;
    public CamSwitch camScript;
    public Animator pAnimator;
    public Transform pColl;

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
        idle,
        idleSwim,
        dodging//,
        //flying,
        //fastFlying,
        //hovering,
    }

    //stort
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;

        startJumpCooldown = jumpCooldown;

        startYScale = transform.localScale.y;

        //switch gravity and direction calc if needed. 
        if (swimming)
        {
            dGravity = waterGravity;
            moveDirection = swimDirection;
            //dWeight = waterWeight;
        }
        else
        {
            dGravity = walkingGravity;
            moveDirection = walkDirection;
            //dWeight = walkingWeight;
        }
        
        //manhandle gravity
        Physics.gravity = new Vector3(0, dGravity, 0);
    }

    //update functions
    private void Update()
    {
        //ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        if(grounded)
        {
            pAnimator.SetBool("IsGrounded", true);

            isJumping = false;
            pAnimator.SetBool("IsJumping", false);

            isFalling = true;
            pAnimator.SetBool("IsFalling", false);
        }
        else
        {
            pAnimator.SetBool("IsGrounded", false);

            if(isJumping && rb.linearVelocity.y > 0 && !inWater || rb.linearVelocity.y < -2 && !inWater)
            {
                isFalling = true;
                pAnimator.SetBool("IsFalling", true);
            }
        }

        if (!inWater && !submerged)
        {
            swimming = false;
        }

        MyInput();
        SpeedControl();
        StateHandler();

        //handle drag
        if (grounded && !inWater && !dodging)
        {
            rb.linearDamping = groundDrag;
        }
        else if (inWater && !dodging)
        {
            rb.linearDamping = waterDrag;
        }
        else
        {
            rb.linearDamping = 0;
        }

        //manhandle gravity
        Physics.gravity = new Vector3(0, dGravity, 0);

        //key chegg
        if (Input.GetKey(KeyCode.W)) wPressed = true;
        else wPressed = false;
        if (Input.GetKey(KeyCode.A)) aPressed = true;
        else aPressed = false;
        if (Input.GetKey(KeyCode.S)) sPressed = true;
        else sPressed = false;
        if (Input.GetKey(KeyCode.D)) dPressed = true;
        else dPressed = false;
    }
    private void FixedUpdate()
    {
        MovePlayer();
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
        if(Input.GetKey(jumpKey) && readyToJump && grounded && !crouching || Input.GetKey(jumpKey) && swimming) 
        {
            if (!swimming)
            {
                isJumping = true;
                pAnimator.SetBool("IsJumping", true);

                readyToJump = false;
            }

            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }

        //start crouch
        if (Input.GetKeyDown(crouchKey) && !swimming && grounded)
        {
            pAnimator.ResetTrigger("StopCrouch");

            crouching = true;

            pColl.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        //stop crouch 
        if (Input.GetKeyUp(crouchKey) || swimming || !grounded)
        {
            pAnimator.SetTrigger("StopCrouch");

            crouching = false;
            pColl.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }

        //dodge
        if (Input.GetKey(dodgeKey) && !crouching && canDodge && swimming && aPressed && !wPressed && !sPressed || Input.GetKey(dodgeKey) && !crouching && canDodge && swimming && dPressed && !wPressed && !sPressed) Dodge();
        if (dodgeCdTimer > 0) dodgeCdTimer -= Time.deltaTime;
    }

    //state wrangler
    private void StateHandler()
    {
        if(rb.linearVelocity.magnitude < 0.1)
        {
            isIdle = true;
            pAnimator.SetBool("IsIdle", true);
        }
        else
        {
            isIdle = false;
            pAnimator.SetBool("IsIdle", false);
        }


        // mode - dodging
        if (dodging)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.dodging;
            desiredMoveSpeed = dodgeSpeed;
            speedChangeFactor = dodgeSpeedChangeFactor;
        }

        //Mode - Crouching
        else if (Input.GetKey(crouchKey) && !submerged)
        {
            pAnimator.SetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
        }

        //Mode - Sprinting
        if (grounded && Input.GetKey(sprintKey) && !submerged && !crouching)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.SetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;
        }

        //mode - Walking
        else if (grounded && !crouching && !submerged)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.SetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        //Mode - Air
        else if (!grounded && !inWater)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.SetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.air;

            if (desiredMoveSpeed < sprintSpeed)
                desiredMoveSpeed = walkSpeed;
            else
                desiredMoveSpeed = sprintSpeed;
        }

        //Mode - Fast Swim
        else if (inWater && submerged && Input.GetKey(sprintKey))
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.SetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.fastSwimming;
            desiredMoveSpeed = fastSwimSpeed;
        }

        //Mode - Slow Swim
        else if (inWater && submerged && Input.GetKey(crouchKey))
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.SetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            state = MovementState.slowSwimming;
            desiredMoveSpeed = slowSwimSpeed;
        }

        //Mode - Swimming
        else if (inWater && submerged)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.SetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            swimming = true;

            state = MovementState.swimming;
            desiredMoveSpeed = swimSpeed;
        }

        //mode - idle
        if(rb.linearVelocity.magnitude < 0.1 && !submerged && !crouching && isIdle)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.ResetTrigger("Swimming");
            pAnimator.SetTrigger("Idle");
            pAnimator.ResetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            idle = true;

            state = MovementState.idle;
        }
        else
        {
            idle = false;
        }

        //mode - Idle Swim
        if (rb.linearVelocity.magnitude < 0.1 && inWater && submerged && isIdle)
        {
            pAnimator.ResetTrigger("Crouch");
            pAnimator.ResetTrigger("Sprint");
            pAnimator.ResetTrigger("Walk");
            pAnimator.ResetTrigger("Air");
            pAnimator.ResetTrigger("Fast Swim");
            pAnimator.ResetTrigger("Slow Swim");
            pAnimator.SetTrigger("Swimming");
            pAnimator.ResetTrigger("Idle");
            pAnimator.SetTrigger("Idle Swim");
            pAnimator.ResetTrigger("CrouchOffer");
            pAnimator.ResetTrigger("Offer");

            idleSwim = true;

            state = MovementState.idleSwim;
        }
        else
        {
            idleSwim = false;
        }

        bool desiredMoveSpeedHasChanged = desiredMoveSpeed != lastDesiredMoveSpeed;
        
        if (lastState == MovementState.dodging) keepMomentum = true;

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
    private void MovePlayer()
    {
        if (state == MovementState.dodging) return;

        //calculate walk direction
        walkDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        //calculate swim direction
        swimDirection = orientation.forward * verticalInput + orientation.right * horizontalInput + orientation.up * jumpInput;

        //switch gravity and direction calc if needed. 
        if (swimming)
        {
            dGravity = waterGravity;
            moveDirection = swimDirection;
            //dWeight = waterWeight;
        }
        else
        {
            dGravity = walkingGravity;
            moveDirection = walkDirection;
            //dWeight = walkingWeight;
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
            if (jumpInput > 0)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, maxYSpeed, rb.linearVelocity.y);
            }
            else if (jumpInput < 0)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -maxYSpeed, rb.linearVelocity.y);
            }
        }
    }

    //dodging
    Transform forwardT;
    private void Dodge()
    {
        if (dodgeCdTimer > 0) return;
        else dodgeCdTimer = dodgeCd;

        if (swimming) useCameraForward = true;
        else useCameraForward = false;

        dodging = true;
        maxYSpeed = maxDodgeYSpeed;

        if (useCameraForward)
        {
            if (camScript.firstPerson)
            {
                forwardT = fpCam;
            }
            else if (camScript.ThirdPerson)
            {
                forwardT = tpCam;
            }
        }
        else
        {
            forwardT = orientation;
        }

        camScript.DoFOV(dodgeFov, 0.25f);

        Vector3 moveDirection = GetDirection(forwardT);
        Vector3 forceToApply;
        if (horizontalInput > 0)
        {
            forceToApply = moveDirection * dodgeForce + orientation.up * dashUpwardForce;
            delayedForceToApply = forceToApply;
        }
        else if (horizontalInput < 0)
        {
            forceToApply = moveDirection * -dodgeForce + orientation.up * dashUpwardForce;
            delayedForceToApply = forceToApply;
        }

        if (disableGravity)
        {
            rb.useGravity = false;
        }

        Invoke(nameof(DelayedDodgeForce), 0.025f);

        Invoke(nameof(ResetDodge), dodgeDuration);
    }
    private Vector3 delayedForceToApply;
    private void DelayedDodgeForce()
    {
        if (resetVel)
            rb.linearVelocity = Vector3.zero;

        rb.AddForce(delayedForceToApply, ForceMode.Impulse);
    }
    private void ResetDodge()
    {
        dodging = false;
        maxYSpeed = 0;

        float oldFOV = camScript.defaultFOV;
        camScript.DoFOV(oldFOV, 0.25f);

        if (disableGravity)
            rb.useGravity = true;

        if(resetVel) 
            rb.linearVelocity = Vector3.zero;
    }
    private Vector3 GetDirection(Transform forwardT)
    {
        Vector3 direction = new Vector3();

        if (allowAllDirections)
        {
            direction = forwardT.right * horizontalInput;
        }
        else
        {
            direction = forwardT.right;
        }

        if (verticalInput == 0)
        {
            direction = forwardT.right;
        }

        return direction.normalized;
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


    //slopes
    private bool OnSlope()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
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
