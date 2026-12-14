using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PizzaShop : MonoBehaviour
{
    [SerializeField] GameObject interactPrompt;
    [SerializeField] KeyCode interactKey = KeyCode.E;

    bool playerInRange;

    void Update()
    {
        var gm = GameManager.Instance;
        bool canInteract = playerInRange && gm && gm.State == GameState.WaitingForOrder;

        if (interactPrompt) interactPrompt.SetActive(canInteract);

        if (canInteract && Input.GetKeyDown(interactKey))
        {
            Debug.Log("Order started");
            gm.StartOrder();
        }
    }

    bool IsPlayer(Collider other) =>
        other.CompareTag("Player") ||
        (other.attachedRigidbody && other.attachedRigidbody.CompareTag("Player"));

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Shop trigger: " + other.name);
        if (IsPlayer(other)) playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other)) playerInRange = false;
    }
}
