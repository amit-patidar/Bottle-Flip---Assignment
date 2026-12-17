using UnityEngine;

namespace FlipStrike
{
    /// <summary>The physical screen's 3D water and floating landing target. Mouse clicks stand in for sensor events.</summary>
    public sealed class TabletopCourt : MonoBehaviour
    {
        [SerializeField] Camera view;
        [SerializeField] Transform floatingTarget;
        [SerializeField] Transform targetBody;
        [SerializeField] ParticleSystem hitSplash;
        [SerializeField] ParticleSystem missSplash;
        [SerializeField] Transform[] impactRings;
        [SerializeField] MeshFilter water;
        Mesh animatedWater;
        Vector3[] vertices;
        float clock, impactAge=10f, hitAge=10f;
        Vector3 impactPoint;
        public const float Radius=1.25f;
        public Vector3 TargetPoint => floatingTarget.position;
        public Camera View => view;
        public Transform TargetBody => targetBody;

        void Awake()
        {
            animatedWater=Instantiate(water.sharedMesh);
            animatedWater.name="AnimatedWaterInstance";
            animatedWater.MarkDynamic(); water.sharedMesh=animatedWater;
            vertices=animatedWater.vertices;
        }
        void OnDestroy() { if(animatedWater) Destroy(animatedWater); }
        void Update()
        {
            float dt=Time.deltaTime; clock+=dt; hitAge+=dt; impactAge+=dt;
            if(floatingTarget.gameObject.activeSelf)
            {
                floatingTarget.localPosition=new Vector3(Mathf.Sin(clock*.29f)*4.05f+Mathf.Sin(clock*.53f)*.35f,
                    .17f+Mathf.Sin(clock*1.8f)*.035f,Mathf.Cos(clock*.37f)*1.22f);
                float bounce=-.14f*Mathf.Exp(-hitAge*5)*Mathf.Sin(hitAge*12);
                targetBody.localPosition=Vector3.up*bounce;
                targetBody.localRotation=Quaternion.Euler(Mathf.Sin(clock*1.3f)*1.8f,0,Mathf.Sin(clock*.9f)*1.7f);
            }
            for(int i=0;i<vertices.Length;i++)
            {
                var v=vertices[i]; v.y=Height(v.x,v.z,clock); vertices[i]=v;
            }
            animatedWater.vertices=vertices; animatedWater.RecalculateNormals();
            for(int i=0;i<impactRings.Length;i++)
            {
                float t=Mathf.Clamp01((impactAge-i*.08f)/1.1f);
                impactRings[i].gameObject.SetActive(t>0 && t<1);
                impactRings[i].position=impactPoint+Vector3.up*.013f;
                impactRings[i].localScale=new Vector3(1+t*3.4f,.02f*(1-t),1+t*3.4f);
            }
        }
        public void ResetCourt()
        {
            clock=0; hitAge=10; impactAge=10;
            floatingTarget.gameObject.SetActive(true);
            floatingTarget.localPosition=new Vector3(0,.17f,1.22f);
            targetBody.localPosition=Vector3.zero; targetBody.localRotation=Quaternion.identity;
            hitSplash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            missSplash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach(var ring in impactRings) ring.gameObject.SetActive(false);
        }
        public void ShowTarget(bool visible) => floatingTarget.gameObject.SetActive(visible);
        public bool TryScreenLanding(Vector2 screen, out Vector3 point, out bool hit)
        {
            point=default; hit=false;
            Ray ray=view.ScreenPointToRay(screen);
            var plane=new Plane(water.transform.up,water.transform.position);
            if(!plane.Raycast(ray,out float distance)) return false;
            point=ray.GetPoint(distance);
            Vector3 local=water.transform.InverseTransformPoint(point);
            if(Mathf.Abs(local.x)>7 || Mathf.Abs(local.z)>3.5f) return false;
            // Project the actual raised disc as well as the water, so the visible target edge stays clickable.
            var discPlane=new Plane(targetBody.up, targetBody.TransformPoint(new Vector3(0,.17f,0)));
            if(discPlane.Raycast(ray,out float discDistance))
            {
                Vector3 onDisc=ray.GetPoint(discDistance);
                Vector3 d=targetBody.InverseTransformPoint(onDisc); d.y=0;
                hit=d.sqrMagnitude<=Radius*Radius;
                if(hit) point=onDisc;
            }
            return true;
        }
        public void PlayLanding(Vector3 point,bool correct)
        {
            impactPoint=new Vector3(point.x,0,point.z); impactAge=0;
            var splash=correct?hitSplash:missSplash;
            splash.transform.position=point+Vector3.up*.015f;
            splash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear); splash.Play();
            if(correct) hitAge=0;
        }
        public static float Height(float x,float z,float t) => Mathf.Sin(x*1.25f+z*.7f+t*1.2f)*.035f+Mathf.Sin(z*2-x*.45f-t*.8f)*.025f;
    }
}
