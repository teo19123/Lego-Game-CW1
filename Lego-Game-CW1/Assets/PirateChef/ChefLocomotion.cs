using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class ChefLocomotion : MonoBehaviour
{
    private Animator animator;
    private CharacterController player;
    private static readonly int Moving = Animator.StringToHash("Moving");

    void Awake()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<CharacterController>();
    }

    void LateUpdate()
    {
        if (!player) return;
        Vector3 velocity = player.velocity;
        velocity.y = 0;
        bool walking = velocity.sqrMagnitude > 0.0001f;
        animator.SetBool(Moving, walking);
        if (walking)
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(velocity), 720f * Time.deltaTime);
    }
}
