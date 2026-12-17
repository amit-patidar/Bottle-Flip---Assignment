using System;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>First-person grip, release, one/two-turn flight, landing and retrieval.</summary>
    public sealed class BottleThrowPlayer : MonoBehaviour
    {
        [Serializable] public sealed class Arm
        {
            public Transform sleeve, forearm, cuff, hand;
        }
        public enum ThrowStage { Held, Windup, Flying, Landed, Retrieving }
        [SerializeField] Transform bottle;
        [SerializeField] Arm rightArm, leftArm;
        [SerializeField] TabletopCourt court;
        [SerializeField] float oneFlipArc = .14f;
        [SerializeField] float twoFlipArc = .16f;
        public event Action<Vector3, bool> Impact;
        public ThrowStage Stage { get; private set; }
        public bool IsBusy => Stage != ThrowStage.Held;
        public int FlipCount { get; private set; }
        public Transform Bottle => bottle;
        public float FlightProgress => Stage == ThrowStage.Flying ? Mathf.Clamp01(age / flightDuration) : 0;
        float age, idleTime, flightDuration;
        bool correct;
        Vector3 aim, targetAnchor, release, retrieveStart, spinAxis;
        Quaternion releaseRotation, retrieveRotation;
        Transform landingTarget;
        readonly Vector3 wristRest = new Vector3(.68f, .38f, -1.57f);
        readonly Vector3 gripOffset = new Vector3(0, .15f, .035f);
        const float HalfBottleHeight = .185f;

        void Start() => ResetPlayer();
        public void ResetPlayer()
        {
            Stage = ThrowStage.Held; age = 0; idleTime = 0; FlipCount = 0;
            landingTarget = null; gameObject.SetActive(true);
            bottle.localScale = Vector3.one;
            PoseArms(wristRest, 0); HoldBottle(wristRest, Quaternion.identity);
        }
        public bool ThrowAt(Vector3 surfacePoint, bool isTarget)
        {
            if (IsBusy || !isActiveAndEnabled) return false;
            aim = surfacePoint; correct = isTarget;
            landingTarget = isTarget ? court.TargetBody : null;
            if (landingTarget) targetAnchor = landingTarget.InverseTransformPoint(surfacePoint);
            FlipCount = Vector3.Distance(wristRest, surfacePoint) > 1.8f ? 2 : 1;
            flightDuration = FlipCount == 2 ? 1.15f : .92f;
            Stage = ThrowStage.Windup; age = 0;
            return true;
        }
        void Update()
        {
            float dt = Time.deltaTime; age += dt; idleTime += dt;
            if (Stage == ThrowStage.Held)
            {
                var wrist = wristRest + new Vector3(Mathf.Sin(idleTime * 1.3f) * .007f, Mathf.Sin(idleTime * 2) * .008f, 0);
                PoseArms(wrist, 0); HoldBottle(wrist, Quaternion.Euler(-4, 0, -7));
            }
            else if (Stage == ThrowStage.Windup)
            {
                float t = Mathf.Clamp01(age / .23f);
                float pull = Mathf.Sin(t * Mathf.PI);
                var wrist = wristRest + new Vector3(-.035f * pull, -.09f * pull + .10f * t, -.13f * pull + .16f * t);
                PoseArms(wrist, 1 - t);
                HoldBottle(wrist, Quaternion.Euler(-32 * pull, 0, -7 * (1 - t)));
                if (t >= 1)
                {
                    release = bottle.position; releaseRotation = bottle.rotation;
                    spinAxis = Vector3.Cross(Vector3.up, (aim - release).normalized).normalized;
                    if (spinAxis.sqrMagnitude < .01f) spinAxis = Vector3.right;
                    Stage = ThrowStage.Flying; age = 0;
                }
            }
            else if (Stage == ThrowStage.Flying)
            {
                float t = FlightProgress;
                var end = LandingSurface() + Vector3.up * HalfBottleHeight;
                bottle.position = Vector3.Lerp(release, end, t) + Vector3.up * (4 * t * (1 - t) * (FlipCount == 2 ? twoFlipArc : oneFlipArc));
                var upright = landingTarget ? landingTarget.rotation : Quaternion.identity;
                bottle.rotation = Quaternion.AngleAxis(360 * FlipCount * t, spinAxis) * Quaternion.Slerp(releaseRotation, upright, t);
                PoseArms(Vector3.Lerp(wristRest + new Vector3(0, .10f, .16f), wristRest, Mathf.SmoothStep(0, 1, t * 2)), 1);
                if (t >= 1)
                {
                    Stage = ThrowStage.Landed; age = 0;
                    Impact?.Invoke(LandingSurface(), correct);
                }
            }
            else if (Stage == ThrowStage.Landed)
            {
                var surface = LandingSurface();
                float settle = .018f * Mathf.Exp(-age * 9) * Mathf.Sin(age * 25);
                bottle.position = surface + Vector3.up * (HalfBottleHeight + settle - (correct ? 0 : Mathf.Min(age * .28f, .15f)));
                bottle.rotation = correct
                    ? landingTarget.rotation * Quaternion.Euler(Mathf.Sin(age * 20) * 6 * Mathf.Exp(-age * 7), 0, 0)
                    : Quaternion.Euler(0, 0, Mathf.SmoothStep(0, 72, age * 2));
                PoseArms(wristRest, 1);
                if (age >= .65f)
                {
                    retrieveStart = bottle.position; retrieveRotation = bottle.rotation;
                    Stage = ThrowStage.Retrieving; age = 0;
                }
            }
            else
            {
                float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(age / .32f));
                bottle.position = Vector3.Lerp(retrieveStart, wristRest + gripOffset, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * .12f;
                bottle.rotation = Quaternion.Slerp(retrieveRotation, Quaternion.Euler(-4, 0, -7), t);
                PoseArms(wristRest, 1 - t);
                if (t >= 1) { Stage = ThrowStage.Held; age = 0; }
            }
        }
        Vector3 LandingSurface() => landingTarget ? landingTarget.TransformPoint(targetAnchor) : aim;
        void HoldBottle(Vector3 wrist, Quaternion rotation)
        {
            bottle.position = wrist + gripOffset; bottle.rotation = rotation;
        }
        void PoseArms(Vector3 wrist, float open)
        {
            PoseArm(rightArm, new Vector3(.38f, .20f, -2.35f), new Vector3(.63f, .18f, -1.99f), wrist, false, open);
            var leftWrist = new Vector3(-.38f, .31f + .005f * Mathf.Sin(idleTime * 2), -1.66f);
            PoseArm(leftArm, new Vector3(-.38f, .20f, -2.35f), new Vector3(-.63f, .13f, -2.02f), leftWrist, true, 1);
        }
        static void PoseArm(Arm arm, Vector3 shoulder, Vector3 elbow, Vector3 wrist, bool left, float open)
        {
            Segment(arm.sleeve, shoulder, elbow, .09f);
            Segment(arm.forearm, elbow, wrist, .063f);
            Vector3 direction = (wrist - elbow).normalized;
            arm.cuff.position = wrist - direction * .07f;
            arm.cuff.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            arm.hand.position = wrist;
            arm.hand.rotation = Quaternion.Euler(12 + 18 * open, left ? 20 : -12, left ? 24 : -8);
        }
        static void Segment(Transform segment, Vector3 from, Vector3 to, float radius)
        {
            segment.position = (from + to) * .5f;
            segment.rotation = Quaternion.FromToRotation(Vector3.up, to - from);
            segment.localScale = new Vector3(radius * 2, (to - from).magnitude * .5f, radius * 2);
        }
    }
}
