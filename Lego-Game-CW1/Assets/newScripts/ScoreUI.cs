using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// HUD: total score, delivery timer, status line, and floating "+150" / "-25" popups.
/// Uses uGUI Canvas + TextMeshPro.
/// </summary>
public class ScoreUI : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text statusText;

    [Header("Popups")]
    [Tooltip("A TMP_Text prefab (UI) used for +/- point popups.")]
    [SerializeField] TMP_Text popupPrefab;
    [Tooltip("Where popups spawn, e.g. an empty RectTransform under the score.")]
    [SerializeField] RectTransform popupParent;
    [SerializeField] Color gainColor = new Color(0.3f, 0.9f, 0.3f);
    [SerializeField] Color lossColor = new Color(0.95f, 0.25f, 0.25f);
    [SerializeField] float popupDuration = 1.2f;
    [SerializeField] float popupRise = 60f;
    [SerializeField] GameObject timerPanel;

    GameManager gm;

    // Start (not OnEnable) so GameManager.Awake has already set Instance.
    void Start()
    {
        gm = GameManager.Instance;
        if (!gm) { Debug.LogWarning("ScoreUI: no GameManager in scene."); return; }

        gm.ScoreChanged  += OnScoreChanged;
        gm.PointsAwarded += ShowPopup;
        gm.StatusChanged += OnStatusChanged;
        OnScoreChanged(gm.Score);
    }

    void OnDestroy()
    {
        if (!gm) return;
        gm.ScoreChanged  -= OnScoreChanged;
        gm.PointsAwarded -= ShowPopup;
        gm.StatusChanged -= OnStatusChanged;
    }

    void Update()
    {
        if (!gm) return;
        bool delivering = gm.State == GameState.Delivering;

        if (timerPanel) timerPanel.SetActive(delivering);
        if (timerText && delivering) timerText.text = $"Time: {gm.OrderTime:0.0}s";
    }

    void OnScoreChanged(int score)
    {
        if (scoreText) scoreText.text = $"Score: {score}";
    }

    void OnStatusChanged(string status)
    {
        if (statusText) statusText.text = status;
    }

    void ShowPopup(int delta)
    {
        if (!popupPrefab || !popupParent || delta == 0) return;
        var popup = Instantiate(popupPrefab, popupParent);
        popup.text = delta > 0 ? $"+{delta}" : delta.ToString();
        popup.color = delta > 0 ? gainColor : lossColor;
        StartCoroutine(AnimatePopup(popup));
    }

    IEnumerator AnimatePopup(TMP_Text popup)
    {
        var rt = popup.rectTransform;
        Vector2 start = rt.anchoredPosition;
        Color c = popup.color;

        for (float t = 0f; t < popupDuration; t += Time.deltaTime)
        {
            float k = t / popupDuration;
            rt.anchoredPosition = start + Vector2.up * popupRise * k;
            c.a = 1f - k;
            popup.color = c;
            yield return null;
        }
        Destroy(popup.gameObject);
    }
}
