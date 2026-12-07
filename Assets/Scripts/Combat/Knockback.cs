using UnityEngine;

// Applies knockback to characters using a Rigidbody
public static class Knockback
{
    public static void Apply(
        HealthTracker target,
        Vector3 sourcePosition,
        float horizontalStrength,
        float verticalStrength)
    {
        if (target == null || target.isDead)
            return;

        if (!target.TryGetComponent<Rigidbody>(out var rb))
            return;

        if (rb.isKinematic)
            return;

        // Calculate direction away from attack
        Vector3 direction =
            target.transform.position - sourcePosition;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = -target.transform.forward;
            direction.y = 0f;
        }

        direction.Normalize();

        Vector3 knockbackVelocity =
            direction * horizontalStrength +
            Vector3.up * verticalStrength;

        // Apply knockback without replacing current movement
        rb.AddForce(
            knockbackVelocity,
            ForceMode.VelocityChange
        );

        Debug.Log("Knockback applied to " + target.name);
    }
}