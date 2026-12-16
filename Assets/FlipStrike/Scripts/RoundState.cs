using System;

namespace FlipStrike
{
    /// <summary>Single owner of the assignment's Level 1 rules. No rendering or input dependencies.</summary>
    public sealed class RoundState
    {
        public const int RequiredFlips = 2;
        public const float Duration = 30f;
        public enum Phase { Ready, Playing, Complete }
        public Phase Current { get; private set; }
        public int Hits { get; private set; }
        public int BaseScore => Hits * 100;
        public int TimeBonus { get; private set; }
        public int TotalScore => BaseScore + TimeBonus;
        public float Remaining { get; private set; } = Duration;
        public event Action<bool> Landing;
        public event Action Finished;

        public void Start()
        {
            Hits = 0; TimeBonus = 0; Remaining = Duration; Current = Phase.Playing;
        }

        public void Tick(float seconds)
        {
            if (Current != Phase.Playing) return;
            Remaining = Math.Max(0f, Remaining - Math.Max(0f, seconds));
            if (Remaining <= 0f) Finish();
        }

        public void Land(bool hit)
        {
            if (Current != Phase.Playing) return;
            if (hit) Hits++;
            Landing?.Invoke(hit);
            if (Hits >= RequiredFlips) Finish();
        }

        void Finish()
        {
            // Award whole seconds still on the clock, avoiding a fractional score.
            TimeBonus = Hits >= RequiredFlips ? (int)Math.Floor(Remaining) * 10 : 0;
            Current = Phase.Complete;
            Finished?.Invoke();
        }
    }
}
