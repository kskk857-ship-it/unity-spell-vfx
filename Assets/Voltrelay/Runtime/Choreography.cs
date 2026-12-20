using UnityEngine;
using static UnityEngine.Mathf;

namespace Voltrelay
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
        protected Choreography(){for(int j=0;j<Shots;j++) goals[j]=Relay(j);}
        public static Vector3 Relay(int i){return i==0?Z*2.76f:i==1?new Vector3(-1.71f,1.36f,5.18f):new Vector3(1.13f,-.17f,7.66f);}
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
        public const float Launch=0.46f, Flight=0.14f, Interval=0.27f, Duration=2.4f;
        static readonly Color Main=new Color(.22f,.33f,1), High=new Color(.69f,.91f,1);
        readonly Vector3[] wire=new Vector3[33],fork=new Vector3[17];
        void Arc(Vector3[] arr,int m,Vector3 a,Vector3 b,float spread,int seed,float power,float progress)
        {
            arr[0]=a;arr[m]=b;
            for(int h=m/2;h>0;h/=2)
            {
                for(int i=h;i<m;i+=2*h)
                    arr[i]=(arr[i-h]+arr[i+h])*.5f+RandomDir(seed+i*9)*(spread*(.23f+.51f*R(seed+11*i)));
                spread*=.57f;
            }
            for(int i=0;i<(int)(m*Clamp01(progress));i++)
            {
                float size=m==32?.22f:.098f*(1-i*.039f);
                Line(Filament,arr[i],arr[i+1],size,White,power);
                if(m==32 && i%3==0) Card(Halo,arr[i],.84f,Main,.45f*power);
            }
        }
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration)return;
            Charge(t,.45f,Unit(goals[0]),.64f);
            for(int j=0;j<Shots;j++)
            {
                var p=j==0?O:goals[j-1];
                var q=goals[j];
                var f=Unit(q-p);
                float dt=t-Launch-Interval*j,age=dt-Flight;
                float trace=Out((t-.17f*j)/.4f)*(1-S((age-.28f)/.72f));
                Disc(Ring,q-Y*.64f,Y,t,.92f,Main,trace);
                Body(q,Y,Z,.32f,.46f,trace);
                Card(Halo,q,.84f,Main,.69f*trace);
                Pulse(q,f,age,.86f,j);
                if(dt<=0 || age>.84f)continue;
                float stage=dt/Flight;
                float power=(1-S((age-.26f)/.58f))*(.74f+.26f*Sin(dt*49));
                int n=817+j*5711+(int)(dt*13)*503;
                Arc(wire,32,p,q,.88f,n,power,stage);
                Arc(fork,16,p,q,.73f,n+813,power*.76f,stage);
                for(int i=0;i<5+detail;i++)
                {
                    int id=3+4*i;
                    if(stage<id/32f)continue;
                    var tip=wire[id]+RandomDir(n+751+i*991)*(.47f+.61f*R(n+i))+f*.48f;
                    Arc(fork,16,wire[id],tip,.45f,n+1537*i,power*.84f,(stage-id/32f)*4);
                }
                Card(Halo,p,1.31f,Main,power);
                if(age>0)
                {
                    Card(Halo,q,2.1f,Main,power);
                    for(int k=0;k<5;k++)
                    {
                        var v=Side(f,k*1.257f+age*7)*.51f;
                        Arc(fork,16,q+v,q-v,.62f,n+k*343,power*.68f,1);
                    }
                }
            }
        }
    }
}
