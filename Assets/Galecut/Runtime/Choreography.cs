using UnityEngine;
using static UnityEngine.Mathf;

namespace Galecut
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck"};
        public static readonly int[] Capacity={8,136,128,112,896,36,144,392};
        const int Focus=0,Halo=1,Mist=2,Wake=3,Filament=4,Ring=5,Core=6,Fleck=7;
        static readonly Vector3 O=Vector3.zero,Y=Vector3.up,Z=Vector3.forward;
        static readonly Color White=Color.white;
        public int detail=2;
        public float brightness=1;
        public Vector3 aim=Z*8;
        public readonly Vector3[] goals=new Vector3[Shots];
        protected Choreography(){for(int j=0;j<Shots;j++) goals[j]=aim;}
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x);return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x);return 1-x*x*x; }
        static Vector3 Unit(Vector3 v){ return v.sqrMagnitude<.0001f?Z:v.normalized; }
        static Vector3 Up(Vector3 f) {return Abs(f.y)>.97f?Z:Y;}
        static Vector3 Side(Vector3 f,float a)
        {
            Vector3 b=Vector3.Cross(Up(f),f).normalized;
            return b*Cos(a)+Vector3.Cross(f,b)*Sin(a);
        }
        static Vector3 RandomDir(int n)
        {
            float y=2*R(n)-1, r=Sqrt(Max(0,1-y*y)), a=R(n+1)*6.283185f;
            return new Vector3(Cos(a)*r,y,Sin(a)*r);
        }
        void Card(int id,Vector3 p,float size,Color tint,float a)
        {
            if(a>.003f && size>.001f) Put(id,p,Z,Y,size,size,tint,a);
        }
        void Disc(int id,Vector3 p,Vector3 axis,float spin,float size,Color tint,float a)
        {
            if(a>.003f && size>.001f) Put(id,p,Side(axis,spin),axis,size,size,tint,a);
        }
        void Line(int id,Vector3 tail,Vector3 head,float width,Color tint,float a)
        {
            Vector3 d=head-tail;
            if(a<=.003f || width<=.001f || d.sqrMagnitude<.00001f)return;
            var f=d.normalized;
            Put(id,(head+tail)*.5f,f,Up(f),width,d.magnitude,tint,a);
        }
        void Speck(Vector3 p,Vector3 dir,float width,float length,Color tint,float a)
        {
            if(a<=.003f || width<.0001f)return;
            var f=Unit(dir);
            Put(Fleck,p,f,Up(f),width,length,tint,a);
        }

        void Body(Vector3 p,Vector3 f,Vector3 up,float w,float h,float a=1)
        {
            if(w>.002f && h>.002f && a>.002f) Put(Core,p,f,up,w,h,White,a);
        }
        void Pulse(Vector3 p,Vector3 f,float q,float size,int seed)
        {
            if(q<0 || q>.81f)return;
            float k=1-S(q/.39f);
            Card(Halo,p,3.33f*size,Main,k*.81f);
            Card(Halo,p,1.17f*size,High,k);
            Disc(Ring,p,f,seed,2.64f*Out(q/.39f)*size,High,k*.79f);
            for(int i=0;i<67;i+=3-detail)
            {
                int n=2513+seed*973+i*17;
                float t=q-.051f*R(n),life=.28f+.46f*R(n+1);
                if(t<=0 || t>=life)continue;
                Vector3 v=(RandomDir(n+2)*(1.41f+3.73f*R(n+4))-f*.57f+Y*.71f)*size;
                Vector3 pos=p+v*t-Y*(t*t*3.8f);
                float a=1-S(t/life);
                if(i<15)
                {
                    Line(Filament,p,pos,.134f*size,High,1-S(t/.26f));
                    Card(Mist,p+v*.131f*Out(t/.36f),(.41f+t*.81f)*size,Main,Sin(PI*t/life)*.55f);
                }
                Speck(pos,v-Y*7.6f*t,(.023f+.054f*R(n+7))*size,(.068f+.185f*a)*size,i%2==0?Main:High,a);
            }
        }
        void Charge(float t,float eventTime,Vector3 f,float size)
        {
            float a=Out(t/.37f)*(1-S((t-eventTime+.08f)/.29f));
            if(a<=0)return;
            Disc(Focus,-f*.19f,f,t*1.9f,2.12f*a*size,White,a);
            Card(Halo,O,1.83f*size,Main,.41f*a);
            for(int i=0;i<64;i+=3-detail)
            {
                float u=(t*(1.4f+R(i))+R(i+42))%1;
                var d=Side(f,i*2.4f+u*1.41f);
                Vector3 p=(d*(.23f+.87f*(1-u))+f*(u*.39f-.15f))*size;
                Speck(p,d-f,.044f,.125f,i%2==0?High:Main,Sin(PI*u)*a);
            }
        }
        public const int Shots=3;
        public const float Launch=0.43f, Flight=0.5f, Interval=0.235f, Duration=2.4f;
        static readonly Color Main=new Color(.09f,.96f,.67f), High=new Color(.72f,1,.91f);
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration)return;
            Charge(t,.78f,Unit(aim),.74f);
            for(int i=0;i<Shots;i++)
            {
                Vector3 dest=goals[i],f=Unit(dest);
                float dt=t-Launch-i*Interval,q=dt-Flight,u=Clamp01(dt/Flight);
                float factor=Out((dt+.31f)/.28f)*(1-S(q/.18f));
                float a=(i==0?.65f:i==1?2.46f:1.53f)+.38f*(u-.5f);
                Vector3 up=Side(f,a),side=Vector3.Cross(up,f);
                Vector3 p=dest*u+up*(.46f*(1-u)) + side*(.35f*Sin(u*PI));
                float scale=factor*(1+.18f*i);
                if(factor>.01f)
                {
                    Body(p,f,up,scale,scale);
                    for(int j=-12;j<=12;j++)
                    {
                        float k=j/12f;
                        Vector3 tip=p+(side*(1.16f*k)+f*(.42f-.96f*k*k))*scale;
                        float light=1-k*k;
                        Vector3 tail=tip-f*(.37f+1.09f*light*Out(u*4));
                        Line(Filament,tail,tip,.104f*scale,Main,.53f*factor);
                        if(j%2==0)Line(Wake,tail,tip,.39f*scale,Main,.21f*factor);
                        Card(Halo,tip,.41f*scale,Main,.16f*factor);
                    }
                    for(int j=0;j<35;j+=3-detail)
                    {
                        float b=(t*3+R(j))%1;
                        var pt=p+side*((R(j+43)-.5f)*2.83f*scale)-f*b*1.51f+up*.18f*Sin(j);
                        Speck(pt,f,.027f,.31f,High,Sin(b*PI)*factor);
                    }
                }
                if(q>=0)
                {
                    float k=1-S(q/.32f);
                    Line(Filament,dest-side*2.01f,dest+side*2.01f,.31f,High,k);
                    Line(Filament,dest-side*1.72f+up*.1f,dest+side*1.72f+up*.1f,.103f,Main,k);
                    Pulse(dest,f,q,.81f,i);
                }
            }
        }
    }
}
