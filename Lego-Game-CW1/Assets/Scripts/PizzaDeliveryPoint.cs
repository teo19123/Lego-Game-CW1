using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class PizzaDeliveryPoint : MonoBehaviour
{
    [SerializeField] private string destinationName;
    [SerializeField] private CharacterController player;
    [SerializeField] private TimerHUD deliveryTimer;

    private bool playerInRange;

    public string DestinationName => destinationName;

    private MeshRenderer highlight;

    public void ShowZone(bool visible)
    {
        if (visible && highlight == null)
        {
            var box = GetComponent<BoxCollider>();
            var volume = new GameObject("Delivery zone highlight");
            volume.transform.SetParent(transform, false);
            volume.transform.localPosition = box.center;
            volume.transform.localScale = box.size;
            volume.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            highlight = volume.AddComponent<MeshRenderer>();
            highlight.sharedMaterial = UnityEngine.UI.Graphic.defaultGraphicMaterial;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_Color", new Color(0.1f, 1f, 0.25f, 0.22f));
            highlight.SetPropertyBlock(tint);
        }

        if (highlight != null)
            highlight.enabled = visible;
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
            deliveryTimer.CompleteDelivery(this);
    }
}
