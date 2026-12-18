using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static DataContainer;


public class FlipManager : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private DataContainer gameData;
    [SerializeField] private FlipRaycaster raycaster;

    [Header("Bottle References")]
    [Tooltip("Assign BottleFlight.")]
    [SerializeField] private Transform bottleRoot;

    [Tooltip("Assign the Animator on FirstPersonPlayer.")]
    [SerializeField] private Animator bottleAnimator;

    [Header("Animator States")]
    [SerializeField] private string idleStateName = "CapGripIdle";
    [SerializeField] private string flipStateName = "ReverseFlipOne";

    [Header("Throw Settings")]
    [SerializeField, Min(0.01f)]
    private float flightDuration = 0.92f;

    [SerializeField, Min(0f)]
    private float arcHeight = 0.5f;

    [Tooltip("Height of the bottle pivot above its base.")]
    [SerializeField, Min(0f)]
    private float landingOffset = 0.185f;

    [SerializeField, Min(0f)]
    private float returnDelay = 0.5f;

    private Vector3 heldLocalPosition;
    private Quaternion heldLocalRotation;

    private Coroutine throwRoutine;


    private void Awake()
    {
        gameData.ResetRound();
        heldLocalPosition = bottleRoot.localPosition;
        heldLocalRotation = bottleRoot.localRotation;

        bottleAnimator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        EventManager.TimeExpired += CompleteRound;
    }

    // Connect this to your Start and Replay buttons.
    public void StartGame()
    {
        CancelThrow();
        ResetBottle();

        gameData.ResetRound();
        gameData.Phase = GamePhase.Playing;

        EventManager.RaiseRoundStarted();
        EventManager.RaiseScoreChanged(gameData.TotalScore);
    }

    private void Update()
    {
        if (gameData.Phase != GamePhase.Playing)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                StartGame();
            return;
        }

        if (!gameData.CanThrow || throwRoutine != null)
            return;

        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        TryThrow(Mouse.current.position.ReadValue());
    }

    private void TryThrow(Vector2 screenPosition)
    {
        if (!raycaster.TryGetLandingPosition(screenPosition, out RaycastHit hit))
        {
            return;
        }

        gameData.IsThrowInProgress = true;

        throwRoutine = StartCoroutine(
            ThrowBottle(hit)
        );
    }

    private IEnumerator ThrowBottle(RaycastHit hit)
    {
        Vector3 startPosition = bottleRoot.position;
        Quaternion startRotation = bottleRoot.rotation;

        // Remember the spot on the surface, even while the buoy moves.
        Transform surface = hit.collider.transform;
        Vector3 localHit = surface.InverseTransformPoint(hit.point);
        Vector3 landingPosition = hit.point;
        Vector3 endPosition = startPosition;

        // FlipBottle's rotation comes from the existing clip.
        bottleAnimator.Play(flipStateName, 0, 0f);
        bottleAnimator.Update(0f);

        float elapsed = 0f;

        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / flightDuration);

            landingPosition = surface.TransformPoint(localHit);
            endPosition = landingPosition + Vector3.up * landingOffset;
            Vector3 position = Vector3.Lerp(startPosition, endPosition, progress);

            position += Vector3.up *Mathf.Sin(progress * Mathf.PI) * arcHeight;

            bottleRoot.position = position;

            // Align the movement root upright at landing.
            // The child animation supplies the flip rotation.
            bottleRoot.rotation = Quaternion.Slerp(startRotation,Quaternion.identity,progress);

            if (elapsed < flightDuration)
                yield return null;
        }

        bottleRoot.SetPositionAndRotation(endPosition,Quaternion.identity);

        HandleLanding(landingPosition, raycaster.IsTarget(hit.collider));

        yield return new WaitForSeconds(returnDelay);

        ResetBottle();

        gameData.IsThrowInProgress = false;
        throwRoutine = null;
    }

    private void HandleLanding(Vector3 point, bool isTargetHit)
    {
        if (gameData.Phase != GamePhase.Playing)
            return;

        if (!isTargetHit)
        {
            gameData.MissedFlips++;
            EventManager.RaiseBottleMissed(point);
            return;
        }

        gameData.SuccessfulFlips++;
        if (gameData.GoalReached)
            gameData.TimeBonus = Mathf.FloorToInt(gameData.RemainingTime) * gameData.bonusPerSecond;

        EventManager.RaiseBottleHit(point);
        EventManager.RaiseScoreChanged(gameData.TotalScore);
        if (gameData.GoalReached)
            CompleteRound();
    }

    private void ResetBottle()
    {
        bottleAnimator.Rebind();
        bottleAnimator.Play(idleStateName, 0, 0f);
        bottleAnimator.Update(0f);

        bottleRoot.localPosition = heldLocalPosition;
        bottleRoot.localRotation = heldLocalRotation;
    }

    private void CompleteRound()
    {
        if (gameData.Phase != GamePhase.Playing)
            return;

        gameData.Phase = GamePhase.Complete;
        EventManager.RaiseRoundCompleted();
    }

    private void CancelThrow()
    {
        if (throwRoutine != null)
        {
            StopCoroutine(throwRoutine);
            throwRoutine = null;
        }

        gameData.IsThrowInProgress = false;
    }

    private void OnDisable()
    {
        EventManager.TimeExpired -= CompleteRound;
        CancelThrow();
    }
}
