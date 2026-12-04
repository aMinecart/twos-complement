using UnityEngine;

public static class PlayerPhysics
{
    // base physics constants
    public const float BASE_ACCEL_RATE = 5.6f;
    public const float BASE_MAX_SPEED = 5.715f;
    public const float BASE_MIN_STOP_SPEED = 1.905f;
    public const float BASE_FRICTION_RATE = 4.8f * 1.1f;
    public const float BASE_GRAVITY_ACCEL = 15.24f;
    public const float BASE_GRAVITY_MULTIPLIER = 1.0f;
    public const float BASE_AIR_REDUCTION_FACTOR = 0.1f;
    public const float BASE_CROUCH_SPEED_PENALTY = 0.5f;
    public const float BASE_JUMP_HEIGHT = 0.1677050983f * 2.5f;
    public const float BASE_AIR_JUMP_STRENGTH_BONUS = 1.75f;
    public const float BASE_FLOAT_STRENGTH = 0.25f;
    public const float BASE_DASH_SPEED = 8.3f;
    public const float BASE_DASH_DISTANCE = 5.644f;
    public const float BASE_MAX_DASH_SPEED = 8.9f;
    public const float BASE_MIN_SLIDE_SPEED = 3.0f;
    public const float BASE_SLIDE_FRICTION_MULTIPLIER = 0.1f;
    public const float BASE_MAX_SLIDE_TURN_RADIANS = 0.6f;


    // base physics functions
    public static Vector3 ApplyGravity(Vector3 currVelocity, float gravityAccel, float gravityMultiplier = 1.0f)
    {
        currVelocity.y -= gravityAccel * gravityMultiplier * Time.fixedDeltaTime;
        return currVelocity;
    }

    public static Vector3 ApplyFriction(Vector3 currVelocity, float frictionRate, float minStopSpeed)
    {
        float currSpeed = currVelocity.magnitude;

        if (currSpeed != 0)
        {
            float control = Mathf.Max(currSpeed, minStopSpeed);
            float speedReduction = control * frictionRate * Time.fixedDeltaTime;

            currVelocity *= (Mathf.Max(currSpeed - speedReduction, 0) / currSpeed);
        }

        return currVelocity;
    }

    public static Vector3 Accelerate(Vector3 currVelocity, VectorNorm3 accelDir, float accelRate, float maxSpeed)
    {
        float projSpeed = Vector3.Dot(currVelocity, accelDir);
        float accelSpeed = accelRate * maxSpeed * Time.fixedDeltaTime;

        if (projSpeed + accelSpeed > maxSpeed)
        {
            accelSpeed = Mathf.Max(maxSpeed - projSpeed, 0);
        }

        return currVelocity + accelSpeed * (Vector3)accelDir;
    }

    public static Vector3 Redirect(Vector3 currVelocity, VectorNorm3 accelDir, float angularAccelRate)
    {
        // MonoBehaviour.print(Vector3.RotateTowards(currVelocity, accelDir, angularAccelRate * Time.fixedDeltaTime, 0.0f) - currVelocity);
        return Vector3.RotateTowards(currVelocity, accelDir, angularAccelRate * Time.fixedDeltaTime, 0.0f);
    }

    public static Vector3 ApplyVerticalForce(Vector3 currVelocity, float forceStrength, float gravityAccel, float gravityMultiplier = 1.0f)
    {
        currVelocity.y = forceStrength * gravityAccel * gravityMultiplier;
        return currVelocity;
    }

    public static Vector3 ApplyDashForce(Vector3 currVelocity, VectorNorm3 dashDir, float dashSpeed, float maxDashSpeed, bool asImpulse = false)
    {
        if (!asImpulse)
        {
            return Mathf.Max(dashSpeed, maxDashSpeed) * (Vector3)dashDir;
        }

        float projSpeed = Vector3.Dot(currVelocity, dashDir);
        if (projSpeed + dashSpeed > maxDashSpeed)
        {
            dashSpeed = Mathf.Max(maxDashSpeed - projSpeed, 0);
        }

        return currVelocity + dashSpeed * (Vector3)dashDir;
    }
}