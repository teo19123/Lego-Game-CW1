using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class ChefLocomotion : MonoBehaviour
{
    private Animator animator;
    private CharacterController player;
    private Transform balance;
    private Transform head;
    private static readonly int Moving = Animator.StringToHash("Moving");

    // Level the Pirate Chef mesh around its local forward axis, independent of yaw.
    private static readonly Quaternion MeshCorrection = Quaternion.Euler(0f, 0f, -3.78f);

    void Awake()
    {
        transform.localRotation *= MeshCorrection;
        balance = transform.Find("Armature/Balance");
        head = balance ? balance.Find("Head") : null;
        animator = GetComponent<Animator>();
        player = GetComponentInParent<CharacterController>();
    }

    void LateUpdate()
    {
        // Remove walk-cycle lean after the Animator has posed the rig.
        // Keep the clip's yaw, vertical bounce and limb rotations.
        if (balance)
            balance.rotation = Quaternion.FromToRotation(balance.up, transform.up) * balance.rotation;
        if (head)
            head.rotation = Quaternion.FromToRotation(head.up, transform.up) * head.rotation;

        if (!player) return;
        Vector3 velocity = player.velocity;
        velocity.y = 0;
        bool walking = velocity.sqrMagnitude > 0.0001f;
        animator.SetBool(Moving, walking);
        if (walking)
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(velocity) * MeshCorrection, 720f * Time.deltaTime);
    }
}
