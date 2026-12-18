using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI FlipText;
    public TextMeshProUGUI TotalFlipText;
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI MaxLevel;

    [Tooltip("Gameplay bottle icons, from left to right.")]
    [SerializeField] private Image[] bottleIcons;

    [Header("Result Screen Text's")]
    public TextMeshProUGUI CurrentLevelTextRes;
    public TextMeshProUGUI CorrectedFlipTextRes;
    public TextMeshProUGUI TotalFlipTextRes;
    public TextMeshProUGUI FlipPointTextRes;
    public TextMeshProUGUI TimeBonusTextRes;
    public TextMeshProUGUI TotalScoreTextRes;

    public GameObject TabPressText;

    public GameObject GameplayPanel;
    public GameObject ResultPanel;

    public DataContainer GameData;

    [Header("Landing Popup")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private RectTransform popupLayer;
    [SerializeField] private TextMeshProUGUI popupText;

    [SerializeField] private Animator popupAnimator;

    private void OnEnable()
    {
        EventManager.RoundStarted += ShowGameplay;
        EventManager.BottleHit += ShowHit;
        EventManager.BottleMissed += ShowMiss;
        EventManager.ScoreChanged += UpdateScore;
        EventManager.RoundCompleted += OnRoundCompleted;
    }

    private void OnDisable()
    {
        EventManager.RoundStarted -= ShowGameplay;
        EventManager.BottleHit -= ShowHit;
        EventManager.BottleMissed -= ShowMiss;
        EventManager.ScoreChanged -= UpdateScore;
        EventManager.RoundCompleted -= OnRoundCompleted;
    }

    private void Start()
    {
        LevelText.text = GameData.levelNumber.ToString();
        MaxLevel.text = GameData.MaxLevelNumber.ToString();
        TotalFlipText.text = GameData.requiredFlips.ToString();
        ShowGameplay();
        UpdateScore(GameData.TotalScore);
    }

    private void ShowGameplay()
    {
        CancelInvoke(nameof(ShowResults));
        popupLayer.gameObject.SetActive(false);
        GameplayPanel.SetActive(true);
        ResultPanel.SetActive(false);
        TabPressText.SetActive(GameData.Phase == DataContainer.GamePhase.Ready);
    }

    private void UpdateScore(int score)
    {
        ScoreText.text = score.ToString("000");
        FlipText.text = GameData.SuccessfulFlips.ToString();
        for (int i = 0; i < bottleIcons.Length; i++)
            bottleIcons[i].color = i < GameData.SuccessfulFlips ? Palette.Lime : Palette.Muted;
    }

    private void ShowHit(Vector3 point) => ShowPopup(point, true);
    private void ShowMiss(Vector3 point) => ShowPopup(point, false);

    private void ShowPopup(Vector3 point, bool hit)
    {
        Vector2 screen = gameplayCamera.WorldToScreenPoint(point);
        RectTransform parent = (RectTransform)popupLayer.parent;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, screen, null, out Vector3 origin);
        popupLayer.position = origin;
        popupText.text = hit ? "+" + GameData.pointsPerHit : "MISS";
        popupLayer.gameObject.SetActive(true);
        popupAnimator.Play(hit ? "HitPopup" : "MissPopup", 0, 0f);
    }

    private void OnRoundCompleted()
    {
        // Let the winning rings play before covering the court.
        if (GameData.GoalReached)
            Invoke(nameof(ShowResults), 0.9f);
        else
            ShowResults();
    }

    private void ShowResults()
    {
        CurrentLevelTextRes.text = GameData.levelNumber.ToString();
        CorrectedFlipTextRes.text = GameData.SuccessfulFlips.ToString();
        TotalFlipTextRes.text = GameData.requiredFlips.ToString();
        FlipPointTextRes.text = GameData.BaseScore.ToString();
        TimeBonusTextRes.text = GameData.TimeBonus.ToString();
        TotalScoreTextRes.text = GameData.TotalScore.ToString();

        popupLayer.gameObject.SetActive(false);
        GameplayPanel.SetActive(false);
        ResultPanel.SetActive(true);
    }
}
