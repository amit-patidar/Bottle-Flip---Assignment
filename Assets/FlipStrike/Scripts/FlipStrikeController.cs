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
        [SerializeField] RectTransform target;
        [SerializeField] RectTransform targetArt;
        [SerializeField] RectTransform wake;
        [SerializeField] CanvasGroup gameplay;
        [SerializeField] CanvasGroup completion;
        [SerializeField] RectTransform resultCard;
        [SerializeField] StrikeEffects effects;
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
        public Vector2 TargetPosition => target.anchoredPosition;
        public const float HitRadius = 150f;
        float motionTime, hitAge=10, endAge, displayedScore;
        Vector2 lastLanding;
        bool hasLanding;
        bool finishing;

        void Awake()
        {
            Round=new RoundState();
            Round.Landing+=OnLanding;
            Round.Finished+=OnFinished;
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
        }
        void Update()
        {
            float dt=Time.deltaTime;
            if(Keyboard.current!=null && Keyboard.current.spaceKey.wasPressedThisFrame && Round.Current!=RoundState.Phase.Playing && !finishing) StartRound();
            // Tick before landing: a click arriving after time expires cannot score.
            Round.Tick(dt);
            if(Round.Current==RoundState.Phase.Playing && Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                var canvas=court.GetComponentInParent<Canvas>();
                var cam=canvas.renderMode==RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                if(RectTransformUtility.ScreenPointToLocalPointInRectangle(court,Mouse.current.position.ReadValue(),cam,out var local)) TryLanding(local);
            }
            hitAge+=dt;
            if(Round.Current!=RoundState.Phase.Complete)
            {
                motionTime+=dt;
                target.anchoredPosition=new Vector2(Mathf.Sin(motionTime*.29f)*460+Mathf.Sin(motionTime*.53f)*65,
                    -30+Mathf.Cos(motionTime*.37f)*130);
                targetArt.localRotation=Quaternion.Euler(0,0,Mathf.Sin(motionTime*.7f)*3);
                float pop=1+.11f*Mathf.Exp(-hitAge*9)*Mathf.Sin(hitAge*22);
                targetArt.localScale=Vector3.one*pop;
                wake.localScale=Vector3.one*(1.01f+Mathf.Sin(motionTime*1.4f)*.025f);
            }
            displayedScore=Mathf.MoveTowards(displayedScore,Round.BaseScore,dt*420);
            RefreshHUD();
            if(Round.Current==RoundState.Phase.Complete) AnimateResult(dt);
        }
        public void StartRound()
        {
            Round.Start(); displayedScore=0; endAge=0; hitAge=10; motionTime=0; finishing=false; hasLanding=false;
            SetGroup(gameplay,true); SetGroup(completion,false); effects.ResetEffect();
            prompt.text="";
            for(int i=0;i<slots.Length;i++) slots[i].localScale=Vector3.one;
            RefreshHUD();
        }
        /// <summary>Accepts court-local coordinates, shared by mouse input and editor verification.</summary>
        public void TryLanding(Vector2 position)
        {
            if(Round.Current!=RoundState.Phase.Playing || position.x < -912 || position.x > 912 || position.y < -340 || position.y > 340) return;
            lastLanding=position; hasLanding=true;
            Round.Land(Vector2.Distance(position,target.anchoredPosition)<=HitRadius);
        }
        void OnLanding(bool hit)
        {
            effects.Play(hasLanding?lastLanding:target.anchoredPosition,hit);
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
