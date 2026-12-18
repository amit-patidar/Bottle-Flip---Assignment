using System;
using UnityEngine;
[CreateAssetMenu(fileName = "GameData", menuName = "Flip Strike/Game Data")]
public class DataContainer : ScriptableObject
{
    public enum GamePhase
    {
        Ready,
        Playing,
        Complete
    }

    [Header("Level Settings")]
    [Min(1)] public int levelNumber = 1;
    [SerializeField, Min(1)] public int MaxLevelNumber = 5;
    [SerializeField, Min(1)] public int requiredFlips = 2;
    [SerializeField, Min(1f)] public float roundDuration = 30f;

    [Header("Scoring Settings")]
    [SerializeField, Min(0)] public int pointsPerHit = 100;
    [SerializeField, Min(0)] public int bonusPerSecond = 10;

    [Header("Timer Feedback")]
    [SerializeField, Min(0f)] public float warningThreshold = 10f;

    // Runtime data: excluded from asset serialization.
    [NonSerialized] public GamePhase Phase=GamePhase.Ready;
    [NonSerialized] public float RemainingTime;
    [NonSerialized] public int SuccessfulFlips;
    [NonSerialized] public int MissedFlips;
    [NonSerialized] public int TimeBonus;
    [NonSerialized] public bool IsThrowInProgress;
    // Derived values avoid storing duplicate information.
    public int BaseScore => SuccessfulFlips * pointsPerHit;
    public int TotalScore => BaseScore + TimeBonus;
    public int TotalAttempts => SuccessfulFlips + MissedFlips;

    public bool CanThrow => Phase == GamePhase.Playing && RemainingTime > 0f && !IsThrowInProgress;
    public bool GoalReached => SuccessfulFlips >= requiredFlips;

    private void OnEnable()
    {
        Phase = GamePhase.Ready;
        RemainingTime = roundDuration;
    }

    public void ResetRound()
    {
        Phase = GamePhase.Ready;
        RemainingTime = roundDuration;
        SuccessfulFlips = 0;
        MissedFlips = 0;
        TimeBonus = 0;
        IsThrowInProgress = false;
    }

}
