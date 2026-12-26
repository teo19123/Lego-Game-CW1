using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class PizzaPickupPoint : MonoBehaviour
{
    [SerializeField] private CharacterController player;
    [SerializeField] private TimerHUD deliveryTimer;

    private bool playerInRange;

    private void Start()
    {
        deliveryTimer.SetWaypoint(player.GetComponentInChildren<arrow>(), transform);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == player)
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == player)
            playerInRange = false;
    }

    private void OnDisable()
    {
        playerInRange = false;
    }

    private void Update()
    {
        if (playerInRange && Keyboard.current?.eKey.wasPressedThisFrame == true)
            deliveryTimer.StartDeliveryTimer();
    }
}
