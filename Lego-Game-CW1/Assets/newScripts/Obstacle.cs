using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] int pointPenalty = 25;
    [SerializeField, Range(0.05f, 1f)] float slowMultiplier = 0.5f;
    [SerializeField] float slowDuration = 2f;
    [SerializeField] float cooldown = 1.5f;

    float lastHitTime = -999f;

    // Puddles, oil slicks: collider with Is Trigger ON
    void OnTriggerEnter(Collider other) => TryHit(other);

    // Cones, bins: collider with Is Trigger OFF
    void OnCollisionEnter(Collision collision) => TryHit(collision.collider);

    void TryHit(Collider other)
    {
        // Works even if the player's collider is on a child object
        var player = other.GetComponentInParent<PlayerMovement>();
        if (!player || Time.time - lastHitTime < cooldown) return;
        lastHitTime = Time.time;

        player.ApplySlow(slowMultiplier, slowDuration);
        if (GameManager.Instance) GameManager.Instance.ApplyPenalty(pointPenalty);
    }
}