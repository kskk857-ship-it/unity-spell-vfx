using UnityEngine;
using static UnityEngine.Mathf;

namespace Frostspike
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
        public const float Launch=0.61f, Flight=0.55f, Interval=0.19f, Duration=2.4f;
        static readonly Color Main=new Color(.14f,.72f,1), High=new Color(.74f,1,1);
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration)return;
            Charge(t,.94f,Unit(aim),1.07f);
            for(int i=0;i<3;i++)
            {
                float dt=t-Launch-i*Interval, u=Clamp01(dt/Flight),q=dt-Flight;
                Vector3 goal=goals[i],f=Unit(goal);
                float a=.73f+2.094f*i+t*.64f;
                Vector3 d=Side(f,a);
                float scale=Out((t-.09f-i*.063f)/.49f);
                Vector3 home=d*(.562f*scale)+f*(.16f+.21f*scale);
                Vector3 p=home*(1-u)+goal*u+d*(1.86f*u*(1-u));
                Vector3 dir=Unit(goal-home+d*(1.86f-3.72f*u));
                if(q<0 && scale>0)
                {
                    Body(p,dir,Side(dir,t*4+i),scale,scale*1.21f);
                    Card(Halo,p,1.23f,Main,.51f*scale);
                    for(int k=0;k<14;k++)
                    {
                        float b=(t*1.78f+R(200+i*14+k))%1;
                        Vector3 r=Side(dir,k*2.4f+t*3);
                        var pt=p+r*(.47f-.31f*b)+dir*(R(k)-.61f);
                        Body(pt,Unit(dir-r),Up(Unit(dir-r)),.21f,.14f,Sin(PI*b)*(1-u)*scale);
                    }
                }
                if(dt>0 && q<.21f)
                {
                    float k=Out(dt/.15f),power=1-S(q/.21f);
                    Line(Wake,p-dir*(2.11f*k),p,.67f,Main,power*.94f);
                    for(int j=0;j<11;j++)
                    {
                        Vector3 r=Side(dir,j*2.4f);
                        Line(Filament,p-dir*k*(1+R(j)*1.4f)+r*.29f,p+r*.12f,.059f,j%2==0?High:Main,power);
                    }
                    Disc(Ring,home,f,0,1.28f*k,Main,1-S(dt/.24f));
                }
                Pulse(goal,f,q,.94f,i);
                if(q>0 && q<.74f)
                for(int j=0;j<25;j+=3-detail)
                {
                    Vector3 v=RandomDir(i*101+j*7)*(.9f+2.7f*R(j+91))-f*.78f+Y*.95f;
                    Vector3 h=Unit(v-Y*6*q+d*Sin(j+13*q));
                    float b=(1-S(q/.71f))*(.26f+.49f*R(j));
                    Body(goal+v*q-Y*(3.91f*q*q),h,Up(h),b,b*.71f);
                }
            }
        }
    }
}
