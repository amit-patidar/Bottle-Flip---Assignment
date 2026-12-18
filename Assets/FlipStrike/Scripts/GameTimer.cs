using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static DataContainer;


public class GameTimer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DataContainer gameData;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image timerFill;

    [Header("Colors")]
    [SerializeField] private Color normalTextColor = Color.white;
    [SerializeField] private Color normalFillColor = Color.green;
    [SerializeField] private Color warningColor = Color.red;

    [Header("Warning Pulse")]
    [SerializeField, Range(0f, 0.5f)]
    private float pulseAmount = 0.1f;

    [SerializeField, Min(0f)]
    private float pulseSpeed = 8f;

    private Vector3 originalTextScale;
    private float warningElapsed;

    private void Awake()
    {
        originalTextScale = timerText.rectTransform.localScale;
    }

    private void OnDisable()
    {
        warningElapsed = 0f;
        if (timerText != null)
            timerText.rectTransform.localScale = originalTextScale;
    }

    private void Start()
    {
        UpdateTimerUI();
    }

    private void Update()
    {
        if (gameData.Phase == GamePhase.Playing)
        {
            gameData.RemainingTime = Mathf.Max(0f,gameData.RemainingTime - Time.deltaTime);

            if (gameData.RemainingTime <= 0f)
            {
                EventManager.RaiseTimeExpired();
            }
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        timerText.text =Mathf.CeilToInt(gameData.RemainingTime).ToString("00");

        timerFill.fillAmount = gameData.RemainingTime / gameData.roundDuration;

        // Keep warning colors when the timer reaches zero.
        bool warning = gameData.RemainingTime <= gameData.warningThreshold;

        timerText.color = warning ? warningColor : normalTextColor;
        timerFill.color = warning ? warningColor : normalFillColor;

        if (warning && gameData.Phase == GamePhase.Playing)
        {
            warningElapsed += Time.deltaTime;

            float pulse = 1f + ((1f - Mathf.Cos(warningElapsed * pulseSpeed)) * 0.5f* pulseAmount);

            timerText.rectTransform.localScale =originalTextScale * pulse;
        }
        else
        {
            warningElapsed = 0f;
            timerText.rectTransform.localScale = originalTextScale;
        }
    }

    
}
