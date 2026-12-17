using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FlipStrike
{
    public sealed class FlipStrikeController : MonoBehaviour
    {
        [Header("Court")]
        [SerializeField] RectTransform court;
        [SerializeField] CanvasGroup gameplay;
        [SerializeField] CanvasGroup completion;
        [SerializeField] RectTransform resultCard;
        [SerializeField] StrikeEffects effects;
        [SerializeField] TabletopCourt tabletop;
        [SerializeField] BottleThrowPlayer player;
        [Header("Gameplay HUD")]
        [SerializeField] TextMeshProUGUI score;
        [SerializeField] TextMeshProUGUI timer;
        [SerializeField] TextMeshProUGUI flips;
        [SerializeField] TextMeshProUGUI prompt;
        [SerializeField] CourtGraphic timerArc;
        [SerializeField] CourtGraphic[] bottles;
        [SerializeField] RectTransform[] slots;
        [Header("Result")]
        [SerializeField] TextMeshProUGUI resultFlips;
        [SerializeField] TextMeshProUGUI resultBase;
        [SerializeField] TextMeshProUGUI resultBonus;
        [SerializeField] TextMeshProUGUI resultTotal;
        [SerializeField] TextMeshProUGUI ready;
        [SerializeField] RectTransform[] pathNodes;

        public RoundState Round { get; private set; }
        public Vector2 TargetPosition => ProjectToCourt(tabletop.TargetPoint);
        float hitAge=10, endAge, displayedScore;
        Vector2 lastLanding;
        bool hasLanding;
        bool finishing;
        Vector3 worldLanding;

        void Awake()
        {
            Round=new RoundState();
            Round.Landing+=OnLanding;
            Round.Finished+=OnFinished;
            if(player) player.Impact+=OnBottleImpact;
            Application.targetFrameRate=60;
            SetGroup(completion,false);
            SetGroup(gameplay,true);
            prompt.text="PRESS SPACE TO START";
            RefreshHUD();
        }
        void OnDestroy()
        {
            if(Round==null) return;
            Round.Landing-=OnLanding; Round.Finished-=OnFinished;
            if(player) player.Impact-=OnBottleImpact;
        }
        void Update()
        {
            float dt=Time.deltaTime;
            if(Keyboard.current!=null && Keyboard.current.spaceKey.wasPressedThisFrame && Round.Current!=RoundState.Phase.Playing && !finishing) StartRound();
            // Tick before landing: a click arriving after time expires cannot score.
            Round.Tick(dt);
            if(Round.Current==RoundState.Phase.Playing && Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryScreenLanding(Mouse.current.position.ReadValue());
            }
            hitAge+=dt;
            displayedScore=Mathf.MoveTowards(displayedScore,Round.BaseScore,dt*420);
            RefreshHUD();
            if(Round.Current==RoundState.Phase.Complete) AnimateResult(dt);
        }
        public void StartRound()
        {
            Round.Start(); displayedScore=0; endAge=0; hitAge=10; finishing=false; hasLanding=false;
            SetGroup(gameplay,true); SetGroup(completion,false); effects.ResetEffect();
            prompt.text="";
            if(tabletop) tabletop.ResetCourt();
            if(player) player.ResetPlayer();
            for(int i=0;i<slots.Length;i++) slots[i].localScale=Vector3.one;
            RefreshHUD();
        }
        /// <summary>Accepts court-local coordinates, shared by mouse input and editor verification.</summary>
        public void TryLanding(Vector2 position)
        {
            var screen=RectTransformUtility.WorldToScreenPoint(court.GetComponentInParent<Canvas>().worldCamera,court.TransformPoint(position));
            TryScreenLanding(screen);
        }
        public void TryScreenLanding(Vector2 screen)
        {
            if(Round.Current!=RoundState.Phase.Playing || !tabletop || (player && player.IsBusy)) return;
            if(!tabletop.TryScreenLanding(screen,out worldLanding,out bool hit)) return;
            if(player) { player.ThrowAt(worldLanding,hit); return; }
            OnBottleImpact(worldLanding,hit);
        }
        void OnBottleImpact(Vector3 point,bool hit)
        {
            if(Round.Current!=RoundState.Phase.Playing) return;
            worldLanding=point;
            lastLanding=ProjectToCourt(worldLanding); hasLanding=true;
            Round.Land(hit);
        }
        Vector2 ProjectToCourt(Vector3 point)
        {
            var screen=tabletop.View.WorldToScreenPoint(point);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(court,screen,court.GetComponentInParent<Canvas>().worldCamera,out var local);
            return local;
        }
        void OnLanding(bool hit)
        {
            if(!hasLanding) worldLanding=tabletop.TargetPoint;
            effects.Play(hasLanding?lastLanding:ProjectToCourt(worldLanding),hit);
            if(tabletop) tabletop.PlayLanding(worldLanding,hit);
            if(hit) hitAge=0;
        }
        void OnFinished() { endAge=0; finishing=true; }
        void RefreshHUD()
        {
            score.text=Mathf.RoundToInt(displayedScore).ToString("000");
            timer.text=Mathf.CeilToInt(Round.Remaining).ToString("00");
            bool warning=Round.Current==RoundState.Phase.Playing && Round.Remaining<=10;
            timer.color=warning?Palette.Warning:Palette.White;
            timer.rectTransform.localScale=Vector3.one*(warning?1+.055f*Mathf.Sin(Time.time*9):1);
            timerArc.color=warning?Palette.Warning:Palette.Lime;
            float arc=Round.Remaining/RoundState.Duration;
            if(Mathf.Abs(timerArc.Arc-arc)>.002f) { timerArc.Arc=arc; timerArc.SetVerticesDirty(); }
            flips.text=Round.Hits+" <color=#97BBC8>/ 2</color>";
            for(int i=0;i<bottles.Length;i++)
            {
                bottles[i].color=i<Round.Hits?Palette.Lime:Palette.Muted;
                bool latest=i==Round.Hits-1;
                slots[i].localScale=Vector3.one*(latest?1+.16f*Mathf.Exp(-hitAge*7)*Mathf.Sin(hitAge*17):1);
            }
        }
        void AnimateResult(float dt)
        {
            endAge+=dt;
            // Allow the second hit to land before the result panel arrives.
            const float delay=.85f;
            if(endAge<delay) return;
            float t=endAge-delay;
            if(finishing)
            {
                finishing=false;
                SetGroup(gameplay,false);
                if(tabletop) tabletop.ShowTarget(false);
                if(player) player.gameObject.SetActive(false);
                SetGroup(completion,true);
                resultFlips.text=Round.Hits+" / 2";
                resultBase.text=Round.BaseScore.ToString("000");
            }
            float entrance=Mathf.Clamp01(t/.55f);
            completion.alpha=1-Mathf.Pow(1-entrance,3);
            resultCard.anchoredPosition=new Vector2(0,40*(1-entrance)*(1-entrance));
            float overshoot=1+2.70158f*Mathf.Pow(entrance-1,3)+1.70158f*Mathf.Pow(entrance-1,2);
            resultCard.localScale=Vector3.one*Mathf.LerpUnclamped(.92f,1,overshoot);
            int bonus=Mathf.RoundToInt(Round.TimeBonus*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.7f,2.0f,t)));
            resultBonus.text="+"+bonus.ToString("000");
            resultTotal.text=(Round.BaseScore+bonus).ToString("000");
            for(int i=0;i<pathNodes.Length;i++)
            {
                float p=Mathf.Clamp01((t-1.2f-i*.1f)/.35f);
                pathNodes[i].localScale=Vector3.one*(.7f+.3f*(1-Mathf.Pow(1-p,3)));
            }
            ready.text=t<2.5f?"":t<3.25f?"GET READY   3":t<4f?"GET READY   2":t<4.75f?"GET READY   1":"PRESS SPACE TO PLAY AGAIN";
        }
        static void SetGroup(CanvasGroup group,bool visible)
        {
            group.gameObject.SetActive(visible); group.alpha=visible?1:0;
            group.interactable=visible; group.blocksRaycasts=visible;
        }
    }
}
