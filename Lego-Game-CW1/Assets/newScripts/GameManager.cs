using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { WaitingForOrder, Delivering }

/// <summary>
/// Core loop: interact with shop -> random house assigned -> timer runs ->
/// reach house -> base score + time bonus -> return to shop -> repeat forever.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Locations")]
    [SerializeField] PizzaShop pizzaShop;
    [SerializeField] List<DeliveryHouse> houses = new();

    [Header("Scoring")]
    [Tooltip("Points every completed order earns, regardless of time.")]
    [SerializeField] int baseScore = 100;
    [Tooltip("Maximum extra points for a very fast delivery.")]
    [SerializeField] int maxTimeBonus = 200;
    [Tooltip("Time bonus lost per second of delivery time.")]
    [SerializeField] float bonusLostPerSecond = 5f;
    [Tooltip("Only apply obstacle penalties while carrying a pizza.")]
    [SerializeField] bool penaltiesOnlyWhileDelivering = true;

    [Header("Obstacles (random from preset spots)")]
    [Tooltip("Empty parent whose children are the possible obstacle positions.")]
    [SerializeField] Transform obstacleSpawnPointsParent;
    [Tooltip("Obstacle prefabs (each needs the Obstacle script + a collider).")]
    [SerializeField] List<GameObject> obstaclePrefabs = new();
    [Tooltip("Obstacles spawned for the first order.")]
    [SerializeField] int obstaclesPerOrder = 8;
    [Tooltip("Add 1 extra obstacle every N completed orders (0 = never gets harder).")]
    [SerializeField] int ordersPerExtraObstacle = 3;
    [SerializeField] int maxObstacles = 20;
    [Tooltip("Used to avoid spawning an obstacle right on top of the player.")]
    [SerializeField] Transform player;
    [SerializeField] float minDistanceFromPlayer = 6f;

    public GameState State { get; private set; } = GameState.WaitingForOrder;
    public int Score { get; private set; }
    public float OrderTime { get; private set; }
    public int OrdersCompleted { get; private set; }
    public DeliveryHouse CurrentHouse { get; private set; }

    /// <summary>Where the arrow should point: the house while delivering, otherwise the shop.</summary>
    public Transform CurrentObjective =>
        State == GameState.Delivering && CurrentHouse ? CurrentHouse.transform
        : pizzaShop ? pizzaShop.transform : null;

    // UI hooks
    public event Action<int> ScoreChanged;     // new total
    public event Action<int> PointsAwarded;    // delta (+ or -), for popups
    public event Action<string> StatusChanged; // "Deliver to House 3", etc.

    DeliveryHouse lastHouse;

    readonly List<Transform> obstacleSpawnPoints = new();
    readonly List<GameObject> spawnedObstacles = new();
    Transform obstacleContainer;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Collect every child of the spawn-point parent as a possible obstacle spot.
        if (obstacleSpawnPointsParent)
            foreach (Transform point in obstacleSpawnPointsParent)
                obstacleSpawnPoints.Add(point);

        // Keeps spawned obstacles tidy in the Hierarchy.
        obstacleContainer = new GameObject("SpawnedObstacles").transform;
    }

    void Start()
    {
        foreach (var h in houses) if (h) h.SetActiveTarget(false);
        StatusChanged?.Invoke("Go to the pizza shop to pick up an order");
        ScoreChanged?.Invoke(Score);
    }

    void Update()
    {
        if (State == GameState.Delivering) OrderTime += Time.deltaTime;
    }

    /// <summary>Called by PizzaShop when the player interacts.</summary>
    public void StartOrder()
    {
        if (State != GameState.WaitingForOrder || houses.Count == 0) return;

        CurrentHouse = PickHouse();
        CurrentHouse.SetActiveTarget(true);
        OrderTime = 0f;
        State = GameState.Delivering;

        SpawnObstacles();

        StatusChanged?.Invoke($"Deliver to {CurrentHouse.DisplayName}!");
    }

    /// <summary>Called by DeliveryHouse when the player reaches it.</summary>
    public void TryCompleteDelivery(DeliveryHouse house)
    {
        if (State != GameState.Delivering || house != CurrentHouse) return;

        int timeBonus = Mathf.Max(0, Mathf.RoundToInt(maxTimeBonus - OrderTime * bonusLostPerSecond));
        int earned = baseScore + timeBonus;
        AddPoints(earned);

        OrdersCompleted++;
        CurrentHouse.SetActiveTarget(false);
        lastHouse = CurrentHouse;
        CurrentHouse = null;
        State = GameState.WaitingForOrder;

        StatusChanged?.Invoke($"Delivered in {OrderTime:0.0}s (+{earned}). Head back to the shop!");
    }

    /// <summary>Called by obstacles.</summary>
    public void ApplyPenalty(int amount)
    {
        if (penaltiesOnlyWhileDelivering && State != GameState.Delivering) return;
        AddPoints(-amount);
    }

    void AddPoints(int delta)
    {
        Score = Mathf.Max(0, Score + delta);
        PointsAwarded?.Invoke(delta);
        ScoreChanged?.Invoke(Score);
    }

    // ---------- Obstacles ----------

    /// <summary>Clears the previous batch and fills a random set of spawn points.</summary>
    void SpawnObstacles()
    {
        ClearObstacles();
        if (obstacleSpawnPoints.Count == 0 || obstaclePrefabs.Count == 0) return;

        // Candidate spots, skipping any too close to the player.
        var candidates = new List<Transform>();
        foreach (var point in obstacleSpawnPoints)
        {
            if (player && Vector3.Distance(point.position, player.position) < minDistanceFromPlayer) continue;
            candidates.Add(point);
        }

        // Shuffle (Fisher–Yates) so we can just take the first N.
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        // More obstacles as the player completes more orders.
        int extra = ordersPerExtraObstacle > 0 ? OrdersCompleted / ordersPerExtraObstacle : 0;
        int count = Mathf.Min(obstaclesPerOrder + extra, maxObstacles, candidates.Count);

        for (int i = 0; i < count; i++)
        {
            var prefab = obstaclePrefabs[UnityEngine.Random.Range(0, obstaclePrefabs.Count)];
            if (!prefab) continue;
            var point = candidates[i];
            spawnedObstacles.Add(Instantiate(prefab, point.position, point.rotation, obstacleContainer));
        }
    }

    void ClearObstacles()
    {
        foreach (var obstacle in spawnedObstacles)
            if (obstacle) Destroy(obstacle);
        spawnedObstacles.Clear();
    }

    DeliveryHouse PickHouse()
    {
        if (houses.Count == 1) return houses[0];
        DeliveryHouse pick;
        do { pick = houses[UnityEngine.Random.Range(0, houses.Count)]; }
        while (pick == lastHouse); // never the same house twice in a row
        return pick;
    }
}
