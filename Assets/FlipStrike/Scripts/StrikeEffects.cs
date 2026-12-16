using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>Reusable landing animation, authored entirely in Unity; objects are pooled.</summary>
    public sealed class StrikeEffects : MonoBehaviour
    {
        [SerializeField] RectTransform[] rings;
        [SerializeField] CourtGraphic[] droplets;
        [SerializeField] TextMeshProUGUI popup;
        float age = 10f;
        bool hit;
        [SerializeField] bool popupOnly;
        Vector2 origin;
        public void Configure(RectTransform[] r, CourtGraphic[] d, TextMeshProUGUI p) { rings=r; droplets=d; popup=p; }
        public void UseWorldSpaceImpacts()
        {
            popupOnly=true;
            foreach(var ring in rings) ring.gameObject.SetActive(false);
            foreach(var drop in droplets) drop.gameObject.SetActive(false);
        }
        public void Play(Vector2 point, bool correct)
        {
            origin=point; hit=correct; age=0;
            popup.text=correct ? "+100" : "MISS";
            popup.color=correct ? Palette.Lime : Palette.White;
            gameObject.SetActive(true);
            Animate();
        }
        public void ResetEffect() { age=10; gameObject.SetActive(false); }
        void Update() { age+=Time.deltaTime; Animate(); }
        void Animate()
        {
            float duration=hit ? 1.25f : .65f;
            if(age>=duration) { gameObject.SetActive(false); return; }
            for(int i=0;!popupOnly && i<rings.Length;i++)
            {
                float t=Mathf.Clamp01((age-i*.07f)/duration);
                float e=1-Mathf.Pow(1-t,3);
                rings[i].anchoredPosition=origin;
                rings[i].sizeDelta=Vector2.one*Mathf.Lerp(hit?160:20,hit?530:250,e);
                rings[i].GetComponent<CourtGraphic>().color=Palette.Alpha(i==0 && hit ? Palette.Lime : Palette.Cyan,(1-t)*.8f);
            }
            for(int i=0;!popupOnly && i<droplets.Length;i++)
            {
                float a=i*2.39996f;
                float speed=(hit?210:115)+(i%4)*25;
                Vector2 velocity=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*speed;
                droplets[i].rectTransform.anchoredPosition=origin+velocity*age+Vector2.down*(130*age*age);
                droplets[i].rectTransform.localScale=Vector3.one*(1-Mathf.Clamp01(age/duration));
                droplets[i].color=Palette.Alpha(i%3==0 && hit?Palette.Lime:Palette.Cyan,1-Mathf.Clamp01(age/duration));
            }
            float u=Mathf.Clamp01(age/duration);
            popup.rectTransform.anchoredPosition=origin+new Vector2(0,hit?150:50)+Vector2.up*(60*(1-Mathf.Pow(1-u,3)));
            popup.rectTransform.localScale=Vector3.one*(1+.18f*Mathf.Sin(Mathf.Clamp01(age/.28f)*Mathf.PI));
            popup.alpha=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,1,u));
        }
    }
}
