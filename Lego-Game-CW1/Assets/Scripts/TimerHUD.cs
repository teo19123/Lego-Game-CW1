using TMPro;
using UnityEngine;

public class TimerHUD : MonoBehaviour
{
    public TMP_Text timerText;
    public float timeLeft = 60f;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text destinationText;
    [SerializeField] private PizzaDeliveryPoint[] deliveryPoints;

    private float deliveryDuration;
    private bool deliveryStarted;
    private int deliveryIndex;
    private int totalScore;

    private arrow waypoint;
    private Transform shop;

    public void SetWaypoint(arrow indicator, Transform pickup)
    {
        waypoint = indicator;
        shop = pickup;
        UpdateDeliveryDisplay();
    }

    private void Awake()
    {
        // Only one component should write the order label.
        if (TryGetComponent(out DeliveryTargetHUD legacy) && legacy.targetText == destinationText)
            legacy.enabled = false;

        deliveryDuration = Mathf.Max(0f, timeLeft);
        timeLeft = deliveryDuration;
        UpdateTimerDisplay();
        UpdateDeliveryDisplay();
    }

    public void StartDeliveryTimer()
    {
        if (deliveryStarted || deliveryPoints == null || deliveryIndex >= deliveryPoints.Length)
            return;

        deliveryStarted = true;
        UpdateDeliveryDisplay();
    }

    public void CompleteDelivery(PizzaDeliveryPoint point)
    {
        if (!deliveryStarted || deliveryPoints[deliveryIndex] != point)
            return;

        totalScore += DeliveryScoring.GetPoints(deliveryDuration - timeLeft);
        deliveryStarted = false;
        deliveryIndex++;
        timeLeft = deliveryDuration;

        UpdateTimerDisplay();
        UpdateDeliveryDisplay();
    }

    private void Update()
    {
        if (!deliveryStarted || timeLeft <= 0f)
            return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    private void UpdateDeliveryDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"SCORE  {totalScore}";

        if (deliveryPoints == null || deliveryPoints.Length == 0)
            return;

        for (int i = 0; i < deliveryPoints.Length; i++)
            deliveryPoints[i].ShowZone(deliveryStarted && i == deliveryIndex);

        if (waypoint != null)
        {
            waypoint.gameObject.SetActive(deliveryIndex < deliveryPoints.Length);
            waypoint.target = deliveryStarted ? deliveryPoints[deliveryIndex].transform : shop;
        }

        if (destinationText == null)
            return;

        if (deliveryIndex == deliveryPoints.Length)
            destinationText.text = "ALL DELIVERIES COMPLETE";
        else if (deliveryStarted)
            destinationText.text = $"{deliveryIndex + 1}/{deliveryPoints.Length}  {deliveryPoints[deliveryIndex].DestinationName}";
        else
            destinationText.text = $"PICK UP PIZZA {deliveryIndex + 1}/{deliveryPoints.Length}";
    }
}
