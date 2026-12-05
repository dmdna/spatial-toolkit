using UnityEngine;
using UnityEngine.UI;

namespace SpatialToolkit
{
    // All diagram coordinates are in canvas units. Each page uses one dynamic mesh.
    public sealed class TutorialDiagram : MaskableGraphic
    {
        int lesson;
        bool imperial;
        float start, t, opacity, sceneAlpha;
        VertexHelper mesh;
        Text readout, gap;
        static readonly Color Mint = new Color(.49f,.94f,.72f), Purple = new Color(.77f,.62f,.97f);
        public static void Create(Transform parent, int page, float time, bool imperial)
        {
            var go = new GameObject("Tutorial illustration",typeof(RectTransform),typeof(CanvasRenderer));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent,false); rect.sizeDelta = new Vector2(424,104); rect.anchoredPosition = new Vector2(0,-113);
            rect.localScale = Vector3.one * 1.28f;
            var art = go.AddComponent<TutorialDiagram>(); art.raycastTarget=false; art.lesson=page; art.start=time; art.imperial=imperial;
            art.readout=ToolkitVisuals.Text(rect,new Vector2(160,18),Vector2.zero,"",14,Mint);
            art.gap=ToolkitVisuals.Text(rect,new Vector2(135,18),Vector2.zero,"",12,Purple);
        }
        struct LabelFrame
        {
            public Vector2 position;
            public string value;
            public Color tint;
            public void Apply(Text label)
            {
                if (!label) return;
                label.rectTransform.anchoredPosition = position;
                label.text = value; label.color = tint;
            }
        }
        LabelFrame lengthFrame, gapFrame;
        void Update()
        {
            lengthFrame.Apply(readout); gapFrame.Apply(gap); SetVerticesDirty();
        }
        float Phase(float a,float b) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        static Vector2 P(float x,float y) => new Vector2(x,y);
        void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color color)
        {
            color.a *= opacity * sceneAlpha;
            int i=mesh.currentVertCount;
            mesh.AddVert(a,color,Vector2.zero); mesh.AddVert(b,color,Vector2.zero);
            mesh.AddVert(c,color,Vector2.zero); mesh.AddVert(d,color,Vector2.zero);
            mesh.AddTriangle(i,i+1,i+2); mesh.AddTriangle(i,i+2,i+3);
        }
        void Line(Vector2 a,Vector2 b,Color color,float width=2)
        {
            Vector2 n=Vector2.Perpendicular((b-a).normalized)*width/2;
            Quad(a-n,a+n,b+n,b-n,color);
        }
        void Box(Vector2 center,float w,float h,Color col,bool fill=false)
        {
            var a=center-P(w,h)/2; var b=a+P(0,h); var c=b+P(w,0); var d=c-P(0,h);
            if(fill) Quad(a,b,c,d,col);
            else { Line(a,b,col); Line(b,c,col); Line(c,d,col); Line(d,a,col); }
        }
        void Dot(Vector2 center,float radius,Color c)
        {
            for(int i=0;i<12;i++) {
                float a=i*Mathf.PI/6,b=a+Mathf.PI/6;
                Quad(center,center+P(Mathf.Cos(a),Mathf.Sin(a))*radius,center+P(Mathf.Cos(b),Mathf.Sin(b))*radius,center,c);
            }
        }
        void Caption(Text label,Vector2 pos,string value,Color color)
        {
            color.a *= opacity * sceneAlpha;
            var frame = new LabelFrame { position = pos, value = value, tint = color };
            if (label == readout) lengthFrame = frame; else gapFrame = frame;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            mesh=vh; vh.Clear(); if(!readout) return;
            const float fade = 0.5f, invisible = 0.05f;
            float speedScale = lesson == 7 ? 1.18f : 1f;
            float duration = (lesson == 0 ? 7.55f : lesson == 11 || lesson == 14 ? 7f : 5f) * speedScale;
            float clock = Mathf.Repeat(Mathf.Max(0, Time.unscaledTime - start), duration + 2 * fade + invisible);
            float transition = clock - duration;
            bool resetting = transition >= fade;
            t = resetting ? 0 : Mathf.Min(clock, duration) / speedScale;
            sceneAlpha = resetting ? Mathf.SmoothStep(0, 1, (transition - fade - invisible) / fade)
                : 1 - Mathf.SmoothStep(0, 1, transition / fade);
            opacity = 1;
            if (lesson == 0) { Welcome(); return; }
            if(lesson==6 || lesson==7) Path();
            else if(lesson==16 || lesson==17) Level();
            else Placement();
        }
        void Welcome()
        {
            Line(P(-160,-43),P(158,-43),Purple); Line(P(-160,-43),P(-160,52),Purple,4);
            var ray=new Color(.83f,.8f,1,.13f);
            Quad(P(-158,44),P(-158,51),P(-77,-43),P(-92,-43),ray);
            Quad(P(-158,23),P(-158,29),P(-92,-43),P(-104,-43),ray);
            Box(P(-120,-35),15,15,Purple,true); Line(P(-120,-29),P(-119,13),Mint);
            for(int i=0;i<5;i++) { var stem=P(-120,-20+7*i); var leaf=stem+P(i%2==0?-8:8,6); Line(stem,leaf,Mint); Dot(leaf,4,Mint); }
            float fade=Phase(5.5f,6), grow=Phase(.5f,1), height=31*Phase(1.25f,1.75f);
            float width=160*grow;
            float slide=1-Phase(1.75f,5.5f);
            Vector2 cabinet=P(8+105*slide+Mathf.Sin(t*12)*slide*Phase(1.75f,2),-24);
            opacity=Phase(1.75f,2.75f);
            Box(cabinet,149,26,new Color(.21f,.23f,.37f),true);
            for(int i=-1;i<=1;i++) Line(cabinet+P(48*i,-12),cabinet+P(48*i,12),ToolkitVisuals.Panel);
            Line(cabinet+P(-66,-12),cabinet+P(-66,-18),Purple); Line(cabinet+P(66,-12),cabinet+P(66,-18),Purple);
            float scale=Phase(2,2.65f), spread=Phase(2.65f,3.4f), fw=48*scale;
            float cx=27*spread;
            opacity=1-fade;
            Line(P(-72,-41),P(-72+width,-41),Mint);
            if(height>0) Box(P(8,-41+height/2),160,height,Mint);
            Caption(readout,P(-72+width/2,-33),grow>0 ? (1.6f*grow).ToString("F3")+" m" : "",Mint);
            for(int i=-1;i<=1;i+=2) Box(P(8+cx*i,19),fw,32*scale,Purple);
            float spacing=Mathf.Max(0,2*cx-fw);
            Caption(gap,P(8,9),spacing>0 ? (spacing*.01f).ToString("F3")+" m" : "",Purple);
            opacity=Phase(3.4f,4.15f);
            for(int i=-1;i<=1;i+=2) {
                Vector2 f=P(8+i*27,19+8*(1-opacity)); Box(f,48,32,Purple);
                if(i<0) { Line(f+P(-18,-10),f+P(-3,8),Purple); Line(f+P(-3,8),f+P(13,-10),Purple); }
                else for(int j=0;j<4;j++) Box(f+P(-15+9*j,-5+j%2*3),6,10+j%2*6,Purple,true);
            }
            opacity=1-fade;
            if(t>=4.15f) {
                float degrees=9*(1-Phase(4.65f,5.5f)); var a=P(-43,35);
                var b=a+P(Mathf.Cos(degrees*Mathf.Deg2Rad),Mathf.Sin(degrees*Mathf.Deg2Rad))*102*Phase(4.15f,4.65f);
                Line(a,b,Mint); Dot(a,2,Mint); Dot(b,2,Mint);
                Caption(gap,(a+b)/2+P(0,8),degrees.ToString("F1")+"°",Mint);
            }
            opacity=fade; Dot(P(-36,-7),5,Purple); Box(P(-36,-2),5,4,Purple,true);
            Box(P(56,-9),20,4,Mint,true); Box(P(58,-5),19,3,Purple,true);
        }
        void Path()
        {
            var a=P(-85,-30); var b=P(60,-30); var c=P(15,32);
            float grow=Phase(.8f,2.2f);
            var end=Vector2.Lerp(a,b,grow);
            if(lesson==7) c += P(28,10)*Phase(3.9f,4.8f);
            Line(a,end,Mint); Dot(a,4*Phase(.2f,.6f),Mint);
            Dot(end,4*Phase(2,2.4f),Mint);
            float closed = lesson == 7 ? Phase(3.6f,3.9f) : 0;
            var lengthColor = Mint;
            lengthColor.a = 1 - closed;
            Caption(readout,(a+end)/2+P(0,10),ToolkitGeometry.Distance(1.45f*grow,imperial),lengthColor);
            if(lesson==7 && t>=2.2f)
            {
                end = Vector2.Lerp(b,c,Phase(2.2f,3));
                Line(b,end,Mint); Dot(end,3,Mint);
                Vector2 cursor = Vector2.Lerp(end,a,Phase(3,3.6f));
                Line(end,cursor,Mint);
                if (t < 3.6f) end = cursor;
            }
            if (lesson == 7)
            {
                var areaColor = Purple;
                areaColor.a = closed;
                float squareMeters = (b.x-a.x)*(c.y-a.y)*0.00005f;
                Caption(gap,(a+b+c)/3,ToolkitGeometry.Area(squareMeters,imperial),areaColor);
            }
            Dot(end,6+2*Mathf.Cos(t*12),new Color(.85f,.85f,1,.55f));
        }
        void Level()
        {
            for(int i=-3;i<=3;i++) Line(P(i*24,-40),P(i*24,40),new Color(.72f,.60f,.90f,.4f));
            for(int i=-2;i<=2;i++) Line(P(-82,i*18),P(82,i*18),new Color(.72f,.60f,.90f,.4f));
            float angle=lesson==17 ? 24*(1-Phase(1,4)) : 18;
            var a=P(-54,-8); var b=a+P(Mathf.Cos(angle*Mathf.Deg2Rad),Mathf.Sin(angle*Mathf.Deg2Rad))*109*Phase(.4f,2);
            Line(a,b,Mint,lesson==17?6:2); Dot(a,4,Mint); Dot(b,4,Mint);
            Caption(readout,(a+b)/2+P(0,13),angle.ToString("F1")+"°",Mint);
        }
        void Placement()
        {
            bool fit=lesson==10 || lesson==11, edit=lesson==11 || lesson==14;
            float move=edit ? Phase(.7f,2.7f) : Phase(0,1.6f);
            Vector2 p=P(-70+100*move,-8+8*move);
            float w=56+30*(edit?Phase(2.8f,4.3f):0);
            float gapWidth=9+(edit?14*Phase(4.5f,6):0);
            Line(P(-145,-34),P(145,-34),Purple);
            Color color=edit || t>2 ? Mint : new Color(.52f,.95f,.72f,.55f);
            if(fit) {
                Vector2 offset=P(15-30*(edit?Phase(4.4f,6.5f):0),12);
                Box(p,w,42,color); Box(p+offset,w,42,color);
                for(int x=-1;x<=1;x+=2) for(int y=-1;y<=1;y+=2) { var corner=p+P(x*w/2,y*21); Line(corner,corner+offset,color); }
            } else {
                for(int i=-1;i<=1;i++) { var f=p+P(i*(w*.6f+gapWidth),0); Box(f,w*.6f,44,Purple); Line(f+P(-3,12),f+P(3,12),Mint); Line(f+P(0,9),f+P(0,15),Mint); }
            }
            var pointer=p+P(0,-19);
            if(!edit) pointer+=P(120,15)*Phase(2.3f,4.5f);
            Dot(pointer,5+2*Phase(1.6f,2),Color.white);
        }
    }
}
