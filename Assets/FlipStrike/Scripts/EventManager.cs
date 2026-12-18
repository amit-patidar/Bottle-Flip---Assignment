using System;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public static partial class EventManager
{
    public static event Action RoundStarted;
    public static event Action<int> ScoreChanged;
    public static event Action<Vector3> BottleHit;
    public static event Action<Vector3> BottleMissed;
    public static event Action TimeExpired;
    public static event Action RoundCompleted;

    public static void RaiseRoundStarted()
    {
        RoundStarted?.Invoke();
    }
    public static void RaiseScoreChanged(int score)
    {
        ScoreChanged?.Invoke(score);
    }
    public static void RaiseBottleHit(Vector3 point)
    {
        BottleHit?.Invoke(point);
    }
    public static void RaiseBottleMissed(Vector3 point)
    {
        BottleMissed?.Invoke(point);
    }

    public static void RaiseTimeExpired()
    {
        TimeExpired?.Invoke();
    }
    public static void RaiseRoundCompleted()
    {
        RoundCompleted?.Invoke();
    }
}
