using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>Original vector geometry: no imported UI, target or VFX artwork.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CourtGraphic : MaskableGraphic
    {
        public enum Form { Disc, Ring, Bottle, Check, Lock, Chevron }
        public Form Shape;
        [Range(0.01f, 1f)] public float Thickness = .08f;
        public float Arc = 1f;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            float size = Mathf.Min(r.width, r.height);
            if (Shape == Form.Disc || Shape == Form.Ring)
            {
                float outer = size * .5f, inner = Shape == Form.Disc ? 0 : outer * (1 - Thickness);
                int segments = Mathf.Max(1, Mathf.CeilToInt(128 * Arc));
                for (int i = 0; i < segments; i++)
                {
                    float a = Mathf.PI * 2 * Arc * i / segments, b = Mathf.PI * 2 * Arc * (i + 1) / segments;
                    Quad(vh, r.center + Polar(a, inner), r.center + Polar(a, outer), r.center + Polar(b, outer), r.center + Polar(b, inner));
                }
            }
            else if (Shape == Form.Bottle)
            {
                Box(vh, r, -.19f, -.39f, .38f, .56f);
                Quad(vh, P(r,-.19f,.17f),P(r,.19f,.17f),P(r,.10f,.29f),P(r,-.10f,.29f));
                Box(vh,r,-.10f,.29f,.20f,.12f);
                Box(vh,r,-.12f,.42f,.24f,.07f);
            }
            else if (Shape == Form.Check)
            {
                Line(vh,P(r,-.30f,0),P(r,-.07f,-.23f),size*.11f);
                Line(vh,P(r,-.07f,-.23f),P(r,.34f,.27f),size*.11f);
            }
            else if (Shape == Form.Lock)
            {
                Box(vh,r,-.24f,-.32f,.48f,.40f);
                Line(vh,P(r,-.16f,.04f),P(r,-.16f,.25f),size*.08f);
                Line(vh,P(r,.16f,.04f),P(r,.16f,.25f),size*.08f);
                Line(vh,P(r,-.16f,.25f),P(r,.16f,.25f),size*.08f);
            }
            else
            {
                Line(vh,P(r,-.18f,-.30f),P(r,.18f,0),size*.1f);
                Line(vh,P(r,.18f,0),P(r,-.18f,.30f),size*.1f);
            }
        }
        static Vector2 Polar(float a,float r) => new Vector2(Mathf.Sin(a)*r, Mathf.Cos(a)*r);
        static Vector2 P(Rect r,float x,float y) => r.center + new Vector2(x*r.width,y*r.height);
        void Box(VertexHelper v,Rect r,float x,float y,float w,float h) => Quad(v,P(r,x,y),P(r,x+w,y),P(r,x+w,y+h),P(r,x,y+h));
        void Line(VertexHelper v,Vector2 a,Vector2 b,float w)
        {
            Vector2 n = new Vector2(-(b-a).y,(b-a).x).normalized*w*.5f;
            Quad(v,a-n,a+n,b+n,b-n);
        }
        void Quad(VertexHelper v,Vector2 a,Vector2 b,Vector2 c,Vector2 d)
        {
            int n=v.currentVertCount;
            v.AddVert(a,color,Vector2.zero); v.AddVert(b,color,Vector2.zero);
            v.AddVert(c,color,Vector2.zero); v.AddVert(d,color,Vector2.zero);
            v.AddTriangle(n,n+1,n+2); v.AddTriangle(n,n+2,n+3);
        }
    }
}
