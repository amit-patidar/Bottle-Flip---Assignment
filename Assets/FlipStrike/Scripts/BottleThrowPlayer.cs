using System;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>Plays authored clips and adapts their travel curve to the clicked target.</summary>
    public sealed class BottleThrowPlayer : MonoBehaviour
    {
        [Serializable] public sealed class Arm { public Transform sleeve, forearm, cuff, hand; }
        public enum ThrowStage { Held, Windup, Flying, Landed, Retrieving }
        [SerializeField] Transform bottle;
        [SerializeField] Arm rightArm, leftArm;
        [SerializeField] TabletopCourt court;
        [Header("Keyframed animation")]
        [SerializeField] Animator animator;
        [SerializeField] Transform bottleFlight, handPose, gripSwing, travel;
        [SerializeField] AnimationClip idleClip, scoopClip, oneFlipClip, twoFlipClip, landingClip, missClip, retrieveClip;
        public event Action<Vector3, bool> Impact;
        public ThrowStage Stage { get; private set; }
        public bool IsBusy => Stage != ThrowStage.Held;
        public int FlipCount { get; private set; }
        public Transform Bottle => bottle;
        public float FlightProgress => Stage == ThrowStage.Flying ? Mathf.Clamp01(age / FlightClip.length) : 0;
        AnimationClip FlightClip => FlipCount == 2 ? twoFlipClip : oneFlipClip;
        AnimationClip ContactClip => correct ? landingClip : missClip;
        float age;
        bool correct;
        Vector3 aim, targetAnchor, release, retrieveStart;
        Quaternion releaseRotation, retrieveRotation;
        Transform landingTarget;
        readonly Vector3 wristRest = new Vector3(.68f, .56f, -1.57f);
        readonly Vector3 capGripInHand = new Vector3(0, .085f, .060f);
        static readonly Vector3 ReferenceViewPosition = new Vector3(0, 1, -2.7f);
        static readonly Quaternion ReferenceViewRotation = Quaternion.Euler(25.71f, 0, 0);
        const float CapHeight = .181f;
        const float BaseHeight = .185f;

        void Start() => ResetPlayer();
        public void ResetPlayer()
        {
            Stage = ThrowStage.Held; age = 0; FlipCount = 0; landingTarget = null;
            gameObject.SetActive(true); bottle.localScale = Vector3.one;
            if (!animator || !bottleFlight) return;
            if (Application.isPlaying) Play(idleClip);
            else { handPose.localPosition = Vector3.zero; gripSwing.localRotation = Quaternion.identity; bottle.localRotation = Quaternion.identity; }
            UpdatePose();
        }
        public bool ThrowAt(Vector3 surfacePoint, bool isTarget)
        {
            if (IsBusy || !isActiveAndEnabled || !animator) return false;
            aim = surfacePoint; correct = isTarget;
            landingTarget = isTarget ? court.TargetBody : null;
            if (landingTarget) targetAnchor = landingTarget.InverseTransformPoint(surfacePoint);
            FlipCount = Vector3.Distance(HandPoint(wristRest), surfacePoint) > 1.5f ? 2 : 1;
            Stage = ThrowStage.Windup; Play(scoopClip); return true;
        }
        void Update()
        {
            age += Time.deltaTime;
            if (Stage == ThrowStage.Windup && age >= scoopClip.length)
            {
                SampleEnd(scoopClip); UpdatePose();
                release = bottleFlight.position; releaseRotation = bottleFlight.rotation;
                Stage = ThrowStage.Flying; Play(FlightClip);
            }
            else if (Stage == ThrowStage.Flying && age >= FlightClip.length)
            {
                SampleEnd(FlightClip); UpdatePose();
                Stage = ThrowStage.Landed; Play(ContactClip);
                Impact?.Invoke(LandingSurface(), correct);
            }
            else if (Stage == ThrowStage.Landed && age >= ContactClip.length)
            {
                SampleEnd(ContactClip); UpdatePose();
                retrieveStart = bottle.position; retrieveRotation = bottle.rotation;
                Stage = ThrowStage.Retrieving; Play(retrieveClip);
            }
            else if (Stage == ThrowStage.Retrieving && age >= retrieveClip.length)
            {
                Stage = ThrowStage.Held; Play(idleClip);
            }
        }
        // Animator evaluates keyframes between Update and LateUpdate.
        void LateUpdate() { if (bottleFlight) UpdatePose(); }
        void Play(AnimationClip clip) { age = 0; animator.Play(clip.name, 0, 0); animator.Update(0); }
        void SampleEnd(AnimationClip clip) { animator.Play(clip.name, 0, 1); animator.Update(0); }
        void UpdatePose()
        {
            PoseArms(wristRest + handPose.localPosition, Stage == ThrowStage.Held || Stage == ThrowStage.Windup ? 0 : 1);
            var heldRotation = Quaternion.Euler(0,court.View.transform.eulerAngles.y,0) * gripSwing.localRotation;
            var heldCentre = rightArm.hand.TransformPoint(capGripInHand) - heldRotation * Vector3.up * CapHeight;
            if (Stage == ThrowStage.Held || Stage == ThrowStage.Windup)
                bottleFlight.SetPositionAndRotation(heldCentre, heldRotation);
            else if (Stage == ThrowStage.Flying)
            {
                float t = Mathf.Clamp01(travel.localPosition.x);
                var end = LandingSurface() + Vector3.up * BaseHeight;
                bottleFlight.position = Vector3.Lerp(release, end, t) + Vector3.up * travel.localPosition.y;
                var upright = landingTarget ? landingTarget.rotation : Quaternion.identity;
                // Reverse rotation is authored in the clip, on the child bottle transform.
                bottleFlight.rotation = Quaternion.Slerp(releaseRotation, upright, t);
            }
            else if (Stage == ThrowStage.Landed)
            {
                bottleFlight.position = LandingSurface() + Vector3.up * (BaseHeight + travel.localPosition.y);
                bottleFlight.rotation = landingTarget ? landingTarget.rotation : Quaternion.identity;
            }
            else
            {
                float t = Mathf.Clamp01(travel.localPosition.x);
                bottleFlight.position = Vector3.Lerp(retrieveStart, heldCentre, t) + Vector3.up * travel.localPosition.y;
                bottleFlight.rotation = Quaternion.Slerp(retrieveRotation, heldRotation, t);
            }
        }
        Vector3 LandingSurface() => landingTarget ? landingTarget.TransformPoint(targetAnchor) : aim;
        void PoseArms(Vector3 wrist, float open)
        {
            var rotation = court.View.transform.rotation * Quaternion.Inverse(ReferenceViewRotation);
            PoseArm(rightArm, HandPoint(new Vector3(.38f, .20f, -2.35f)), HandPoint(new Vector3(.63f, .18f, -1.99f)), HandPoint(wrist), false, open, rotation);
            PoseArm(leftArm, HandPoint(new Vector3(-.38f, .20f, -2.35f)), HandPoint(new Vector3(-.63f, .13f, -2.02f)),
                HandPoint(new Vector3(-.38f, .31f + handPose.localPosition.y * .15f, -1.66f)), true, 1, rotation);
        }
        Vector3 HandPoint(Vector3 referencePoint) => court.View.transform.TransformPoint(Quaternion.Inverse(ReferenceViewRotation) * (referencePoint - ReferenceViewPosition));
        static void PoseArm(Arm arm, Vector3 shoulder, Vector3 elbow, Vector3 wrist, bool left, float open, Quaternion viewRotation)
        {
            Segment(arm.sleeve, shoulder, elbow, .09f); Segment(arm.forearm, elbow, wrist, .063f);
            Vector3 direction = (wrist - elbow).normalized;
            arm.cuff.position = wrist - direction * .07f; arm.cuff.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            arm.hand.position = wrist; arm.hand.rotation = viewRotation * Quaternion.Euler(12 + 18 * open, left ? 20 : -12, left ? 24 : -8);
        }
        static void Segment(Transform segment, Vector3 from, Vector3 to, float radius)
        {
            segment.position = (from + to) * .5f; segment.rotation = Quaternion.FromToRotation(Vector3.up, to - from);
            segment.localScale = new Vector3(radius * 2, (to - from).magnitude * .5f, radius * 2);
        }
    }
}
