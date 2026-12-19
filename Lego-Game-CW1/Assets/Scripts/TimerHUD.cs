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

    private void Awake()
    {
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

        if (destinationText == null || deliveryPoints == null || deliveryPoints.Length == 0)
            return;

        if (deliveryIndex == deliveryPoints.Length)
            destinationText.text = "ALL DELIVERIES COMPLETE";
        else if (deliveryStarted)
            destinationText.text = $"{deliveryIndex + 1}/{deliveryPoints.Length}  {deliveryPoints[deliveryIndex].DestinationName}";
        else
            destinationText.text = $"PICK UP PIZZA {deliveryIndex + 1}/{deliveryPoints.Length}";
    }
}
