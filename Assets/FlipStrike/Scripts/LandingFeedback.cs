using UnityEngine;

public class LandingFeedback : MonoBehaviour
{
    [SerializeField] private Animator rings;

    private void OnEnable()
    {
        EventManager.BottleHit += PlayHit;
        EventManager.BottleMissed += PlayMiss;
        EventManager.RoundStarted += ResetFeedback;
    }

    private void OnDisable()
    {
        EventManager.BottleHit -= PlayHit;
        EventManager.BottleMissed -= PlayMiss;
        EventManager.RoundStarted -= ResetFeedback;
    }

    private void PlayHit(Vector3 point)
    {
        Play(point, "HitRings");
    }

    private void PlayMiss(Vector3 point)
    {
        Play(point, "MissRings");
    }
    

    private void Play(Vector3 point, string state)
    {
        rings.transform.position = point + Vector3.up * 0.015f;
        rings.Play(state, 0, 0f);
    }

    private void ResetFeedback()
    {
        rings.Play("Idle", 0, 0f);
    }
}
