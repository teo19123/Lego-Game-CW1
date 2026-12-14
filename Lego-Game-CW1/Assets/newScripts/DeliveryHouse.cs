using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DeliveryHouse : MonoBehaviour
{
    [SerializeField] string displayName = "";
    [SerializeField] GameObject targetMarker;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;

    public void SetActiveTarget(bool active)
    {
        if (targetMarker) targetMarker.SetActive(active);
    }

    bool IsPlayer(Collider other) =>
        other.CompareTag("Player") ||
        (other.attachedRigidbody && other.attachedRigidbody.CompareTag("Player"));

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{name} trigger hit by {other.name}");
        if (IsPlayer(other) && GameManager.Instance)
            GameManager.Instance.TryCompleteDelivery(this);
    }
}