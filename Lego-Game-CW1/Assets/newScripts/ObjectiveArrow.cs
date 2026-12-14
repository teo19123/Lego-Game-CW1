using UnityEngine;

/// <summary>
/// Floats above the player and points (flat, yaw only) at the current objective:
/// the house while delivering, the pizza shop otherwise.
/// Keep this object OUTSIDE the player hierarchy so it doesn't inherit the player's rotation.
/// The arrow model should point along +Z (put it under an empty and rotate the child if not).
/// </summary>
public class ObjectiveArrow : MonoBehaviour
{
    [SerializeField] Transform player;
    [Tooltip("Child holding the arrow mesh; hidden when close to the target.")]
    [SerializeField] GameObject visual;
    [SerializeField] Vector3 offset = new Vector3(0f, 2.5f, 0f);
    [SerializeField] float turnSpeed = 10f;
    [SerializeField] float hideDistance = 3f;
    [SerializeField] float heightAbove = 1.5f;
    [SerializeField] float distanceBehind = 1f;
    [SerializeField] Transform cameraTransform; // leave empty to use Main Camera
    [Header("Bob")]
    [SerializeField] float bobHeight = 0.15f;
    [SerializeField] float bobSpeed = 3f;

    void LateUpdate()
    {
        var gm = GameManager.Instance;
        if (!player || !gm) return;

        if (!cameraTransform && Camera.main) cameraTransform = Camera.main.transform;

        Vector3 back = Vector3.zero;
        if (cameraTransform)
        {
            back = -cameraTransform.forward;
            back.y = 0f;
            back.Normalize();
        }

        transform.position = player.position
                           + Vector3.up * heightAbove
                           + back * distanceBehind
                           + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        Transform target = gm.CurrentObjective;
        if (!target) { SetVisible(false); return; }

        Vector3 toTarget = target.position - player.position;
        toTarget.y = 0f;

        SetVisible(toTarget.magnitude > hideDistance);
        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        // Frame-rate independent smoothing
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
    }

    void SetVisible(bool v)
    {
        if (visual && visual.activeSelf != v) visual.SetActive(v);
    }
}
