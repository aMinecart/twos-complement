using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class MovementController : MonoBehaviour
{
    // player input management variables
    public Vector2 moveInputDir { get; private set; } = Vector2.zero;
    public Vector2 lookInputDir { get; private set; } = Vector2.zero;
    private bool attemptJump = false;
    private bool attemptDash = false;
    private bool holdCrouch = false;

    // player status variables
    public bool grounded { get; private set; } = false;
    public bool inCrouch { get; private set; } = false;
    public bool inSlide { get; private set; } = false;

    public float timeToDashEnd { get; private set; } = 0.0f;
    public bool inDash => (timeToDashEnd > 0);
    
    public int currAirJumps { get; private set; } = 0;
    public int currAirDashes { get; private set; } = 0;
    public int currEnergy { get; private set; } = 2;
    public float timeToNextEnergy { get; private set; } = 0.0f;

    // inputs to collision detection system
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float maxGroundDistance = 0.02f;

    // relevant player components
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    public StatsManager playerStats { get; private set; }
    [SerializeField] private GameObject itemOrigin;
    private CameraController playerCamera;

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInputDir = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        //movement stops when paused/death screen 
        if(Time.timeScale == 0f)
        {
            return; 
        }

        Vector2 readVal = context.ReadValue<Vector2>();
        lookInputDir = new Vector2(
            lookInputDir.x + playerStats.look_sensitivity * readVal.x,
            Mathf.Clamp(
                lookInputDir.y + playerStats.look_sensitivity * readVal.y,
                -playerStats.vert_look_range_degrees / 2,
                playerStats.vert_look_range_degrees / 2
            )
        );
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && Time.timeScale > 0f)
        {
            attemptJump = true;
        }

        if (context.canceled)
        {
            attemptJump = false;
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed && Time.timeScale > 0f)
        {
            attemptDash = true;
        }

        if (context.canceled)
        {
            attemptDash = false;
        }
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            holdCrouch = true;
        }

        if (context.canceled)
        {
            holdCrouch = false;
        }
    }

    void Awake()
    {
        groundMask = LayerMask.GetMask("Terrain");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        playerStats = GetComponent<StatsManager>();
        playerCamera = GetComponentInChildren<CameraController>();
    }

    // FixedUpdate is called once per fixed framerate frame
    void FixedUpdate()
    {
        // disable movement if the game is not active
        if (GameManager.instance.CurrentState != GameManager.GameState.Playing)
        {
            rb.linearVelocity = Vector3.zero;
            this.enabled = false;
            return;
        }

        // update player rotation
        rb.MoveRotation(Quaternion.Euler(0.0f, lookInputDir.x, 0.0f));
        itemOrigin.transform.rotation = Quaternion.Euler(-lookInputDir.y, lookInputDir.x, 0.0f);

        // check if player is grounded by protuding a sphere below the player's collider
        Bounds bounds = capsuleCollider.bounds;
        grounded = Physics.CheckSphere(position: bounds.center - new Vector3(0, bounds.extents.y, 0),
                                       radius: maxGroundDistance,
                                       layerMask: groundMask);
        
        // skip physics calculations if player cannot move
        if (rb.isKinematic)
        {
            return;
        }
        
        // perform dash specific physics calculations if in ground dash
        if (inDash)
        {
            // check if dash jump is possible and was requested
            if (playerStats.dash_jump_enabled && attemptJump && currEnergy > 0)
            {
                // check if player timed dash jump correctly
                float timeSinceDash = playerStats.dash_distance / playerStats.dash_speed - timeToDashEnd;
                float dashJumpWindowEnd = playerStats.dash_jump_window_start + playerStats.dash_jump_window_duration;
                if (timeSinceDash >= playerStats.dash_jump_window_start && timeSinceDash <= dashJumpWindowEnd)
                {
                    // apply jump force to player equivalent to air jump
                    rb.linearVelocity = PlayerPhysics.ApplyVerticalForce(
                        currVelocity: rb.linearVelocity,
                        forceStrength: playerStats.jump_height * playerStats.air_jump_strength_bonus,
                        gravityAccel: playerStats.gravity_accel,
                        gravityMultiplier: playerStats.gravity_multiplier
                    );

                    // record energy cost and begin regenerating energy if not already generating
                    currEnergy--;
                    RequestEnergyRegen();

                    // end dash prematurely
                    timeToDashEnd = 0.0f;
                    StopCoroutine(nameof(HandleDashTimer));

                    print("Dash jump!");
                }
            }

            // apply gravity to the player if off the ground
            if (!grounded) 
            {
                rb.linearVelocity = PlayerPhysics.ApplyGravity(
                    currVelocity: rb.linearVelocity,
                    gravityAccel: playerStats.gravity_accel,
                    gravityMultiplier: playerStats.gravity_multiplier
                );
            }

            // player not allowed to move in ground dash
            return;
        }

        // update player hitbox if player meest crouch requirements
        if (holdCrouch && !inCrouch)
        {
            Crouch(onGround: grounded);
            inCrouch = true;
        }
        else if (!holdCrouch && inCrouch)
        {
            Uncrouch();
            inCrouch = false;
        }

        // retrieve player movement constants from player stats
        float accelRate = playerStats.accel_rate;
        float maxMoveSpeed = playerStats.max_move_speed;
        float jumpHeight = playerStats.jump_height;
        float frictionRate = playerStats.friction_rate;

        // reset air jumps/dashes and modify player constants if in grounded crouch
        if (grounded)
        {
            // start slide if palyer satisfies slide conditions
            if (!inSlide && inCrouch && rb.linearVelocity.magnitude > playerStats.max_move_speed + playerStats.slide_tolerance)
            {
                inSlide = true;
            }

            // reduce friction if player is sliding
            if (inSlide)
            {
                frictionRate *= playerStats.slide_friction_multiplier;
            }

            // reduce max speed if player is crouching
            if (inCrouch) 
            {
                maxMoveSpeed *= playerStats.crouch_speed_penalty;
            }

            currAirJumps = 0; // reset air jumps
            currAirDashes = 0; // reset air dashes
        }
        else // modify player constants for airborne movement
        {
            accelRate /= playerStats.air_reduction_factor; // air acceleration increases if max move speed decreases
            maxMoveSpeed *= playerStats.air_reduction_factor;
            jumpHeight *= playerStats.air_jump_strength_bonus;
            frictionRate *= playerStats.air_reduction_factor * 0.1f;
        }

        // apply dynamic friction based on player state
        rb.linearVelocity = PlayerPhysics.ApplyFriction(
            currVelocity: rb.linearVelocity,
            frictionRate: frictionRate,
            minStopSpeed: playerStats.min_stop_speed
        );

        // speed calculation for testing
        // float oldSpeed = rb.linearVelocity.ToXZVector2().magnitude;

        // rotate user-inputted move direction to match rigidbody's current rotation
        VectorNorm3 wishDir = new VectorNorm3(rb.rotation * moveInputDir.ToXZVector3());

        // handle sliding state
        if (inSlide)
        {
            // end slide if conditions no longer met
            if (!(grounded && inCrouch) || rb.linearVelocity.magnitude <= maxMoveSpeed)
            {
                inSlide = false;
            }
            else
            {
                // shift player speed towards player's desired direction
                rb.linearVelocity = PlayerPhysics.Redirect(
                    currVelocity: rb.linearVelocity,
                    accelDir: wishDir,
                    angularAccelRate: playerStats.max_slide_turn_radians
                );
            }
        }
        else
        {
            // apply accleration based on player's desired move direction
            rb.linearVelocity = PlayerPhysics.Accelerate(
                currVelocity: rb.linearVelocity,
                accelDir: wishDir,
                accelRate: accelRate,
                maxSpeed: maxMoveSpeed
            );
        }

        // apply jump force if player meets jump requirements
        if (attemptJump && (grounded || currAirJumps < playerStats.max_air_jumps && currEnergy > 0))
        {
            // apply jump force to player
            rb.linearVelocity = PlayerPhysics.ApplyVerticalForce(
                currVelocity: rb.linearVelocity,
                forceStrength: jumpHeight,
                gravityAccel: playerStats.gravity_accel,
                gravityMultiplier: playerStats.gravity_multiplier
            );

            if (!grounded)
            {
                // record air jump being performed
                currAirJumps++;

                // record energy cost and begin regenerating energy if not already generating
                currEnergy--;
                RequestEnergyRegen();
            }
        }
        
        // apply dash force if player meets dash requirements
        if (attemptDash && !inDash && wishDir != Vector3.zero &&
            currEnergy > 0 &&
            (grounded || currAirDashes < playerStats.max_air_dashes))
        {
            // end crouch if player was crouching
            if (inCrouch)
            {
                Uncrouch();

                inCrouch = false;
                inSlide = false; // reset slide status in case the player was also sliding
            }

            // apply dash force dynamically based on if player is touching the ground
            rb.linearVelocity = PlayerPhysics.ApplyDashForce(
                currVelocity: rb.linearVelocity,
                dashDir: wishDir,
                dashSpeed: playerStats.dash_speed,
                maxDashSpeed: playerStats.max_dash_speed,
                asImpulse: !grounded
            );

            if (grounded)
            {
                // lock player in ground dash until timer expires
                StartCoroutine(HandleDashTimer(Time.fixedTime, playerStats.dash_distance / playerStats.dash_speed));
            }
            else
            {
                // record air dash being performed
                currAirDashes++;

                // reset player's vertical speed 
                // NOTE: should technically be replaced with zeroing player vertical speed and
                //       a brief freeze to gravity instead
                rb.linearVelocity = PlayerPhysics.ApplyVerticalForce(
                    currVelocity: rb.linearVelocity,
                    forceStrength: playerStats.float_strength,
                    gravityAccel: playerStats.gravity_accel,
                    gravityMultiplier: playerStats.gravity_multiplier
                );
            }

            // record energy cost and begin regenerating energy if not already generating
            currEnergy--;
            RequestEnergyRegen();
        }

        // apply gravity to the player when off the ground
        if (!grounded)
        {
            rb.linearVelocity = PlayerPhysics.ApplyGravity(
                currVelocity: rb.linearVelocity,
                gravityAccel: playerStats.gravity_accel,
                gravityMultiplier: playerStats.gravity_multiplier
            );
        }

        attemptJump = false; // prevent player from jumping until they release and press the button again
        attemptDash = false; // prevent player from dashing until they release and press the button again

        // display current movement information
        // print($"input vector: {moveInputDir}");
        // print($"speed: {rb.linearVelocity.magnitude}, velocity: {rb.linearVelocity}");
        // print($"acceleration this frame: {rb.linearVelocity.ToXZVector2().magnitude - oldSpeed}");
        // print($"grounded: {grounded}, in crouch: {inCrouch}, in dash: {inDash}, in slide: {inSlide}");
        // print($"sliding worth it: {rb.linearVelocity.magnitude > playerStats.max_move_speed}");
        // print($"current energy: {currEnergy}, current max speed {playerStats.max_move_speed}");
    }

    private void ShiftComponents(Vector3 offset)
    {
        capsuleCollider.center += offset;
        playerCamera.offset += offset;
        itemOrigin.transform.localPosition += offset;
    }

    private void Crouch(bool onGround)
    {
        capsuleCollider.height /= 2;

        float yOffset = (onGround ? -1 : 1) * capsuleCollider.height / 2;
        ShiftComponents(new Vector3(0, yOffset, 0));
    }

    private void Uncrouch()
    {
        itemOrigin.transform.localPosition = CameraController.cameraBaseOffset;
        playerCamera.offset = CameraController.cameraBaseOffset;
        capsuleCollider.center = Vector3.zero;

        capsuleCollider.height *= 2;
    }

    private IEnumerator HandleDashTimer(float startTime, float duration)
    {
        float endTime = startTime + duration;
        float tolerance = 100 * Mathf.Epsilon;

        while (Time.fixedTime + tolerance < endTime)
        {
            // push back endTime if the game is paused
            if (GameManager.instance.CurrentState != GameManager.GameState.Playing)
            {
                endTime += Time.fixedDeltaTime;
            }

            timeToDashEnd = endTime - Time.fixedTime;
            // print($"Time to next dash: {timeToDashEnd}");
            yield return new WaitForFixedUpdate();
        }

        timeToDashEnd = 0.0f;
    }

    private IEnumerator HandleEnergyRegen(float startTime, float duration)
    {
        float endTime = startTime + duration;
        float tolerance = 100 * Mathf.Epsilon;

        while (Time.fixedTime + tolerance < endTime)
        {
            // push back endTime if the game is paused
            if (GameManager.instance.CurrentState != GameManager.GameState.Playing)
            {
                endTime += Time.fixedDeltaTime;
            }

            timeToNextEnergy = endTime - Time.fixedTime;
            // print($"Time to next energy: {timeToNextEnergy}");
            yield return new WaitForFixedUpdate();
        }

        timeToNextEnergy = 0.0f;

        // regenerate 1 energy and continue regeneration if needed
        currEnergy++;
        if (currEnergy < playerStats.max_energy)
        {
            StartCoroutine(HandleEnergyRegen(Time.fixedTime, duration));
        }
    }

    public void RequestEnergyRegen()
    {
        // verify the player is not at max energy and energy is not already regenerating
        if (currEnergy < playerStats.max_energy && timeToNextEnergy == 0.0f)
        {
            // safe to begin energy regeneration
            StartCoroutine(HandleEnergyRegen(Time.fixedTime, playerStats.energy_regen_time));
        }
    }

    // dangerous function... make sure to always reset timeToNextEnergy to zero before stopping HandleEnergyRegen
    public void RestoreEnergy(int amount)
    {
        if (currEnergy < playerStats.max_energy)
        {
            // give the player specified amount energy, but only up to maximum limit
            currEnergy = System.Math.Min(currEnergy + amount, playerStats.max_energy);

            // stop regenerating energy if doing so would put player over the max
            if (currEnergy == playerStats.max_energy)
            {
                // make sure to always reset timeToNextEnergy to zero before stopping HandleEnergyRegen
                StopCoroutine(nameof(HandleEnergyRegen));
                timeToNextEnergy = 0.0f;
            }
        }
    }

    /*
    void OnDrawGizmosSelected()
    {
        if (capsuleCollider == null) { return; }

        Bounds bounds = capsuleCollider.bounds;
        Gizmos.color = Color.azure;
        Gizmos.DrawSphere(bounds.center - new Vector3(0, bounds.extents.y, 0), maxGroundDistance);
    }
    */
}