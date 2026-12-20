using UnityEngine;
using static UnityEngine.Mathf;

namespace Gloomstar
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
        public const int Shots=1;
        public const float Launch=0.57f, Flight=0.59f, Interval=0f, Duration=2.4f;
        static readonly Color Main=new Color(.67f,.14f,1), High=new Color(1,.37f,.94f);
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration)return;
            Vector3 dest=goals[0],f=Unit(dest);
            float dt=t-Launch,u=Clamp01(dt/Flight),q=dt-Flight;
            float power=Out(t/.44f)*(1-S(q/.12f));
            float turn=6*t+13*t*t;
            Vector3 p=dest*u+Y*(.46f*Sin(u*PI));
            Vector3 normal=Unit(f+Side(f,.47f)*(.42f+.57f*Sin(t*4)));
            Disc(Focus,-f*.18f,f,-2*t,2.01f*Out(t/.43f),White,1-S(dt/.28f));
            Body(p,normal,Side(normal,turn),power*1.13f,power);
            Card(Halo,p,2.63f,Main,.61f*power);
            for(int i=0;i<4;i++)
            {
                Vector3 prev=O;
                for(int j=0;j<22;j++)
                {
                    float v=j/22f;
                    float a=turn+2.23f+i*PI*.5f-v*1.34f;
                    Vector3 point=p+Side(normal,a)*power*(.755f-.076f*v)-f*v*1.73f*Out(u*5);
                    if(j>0) Line(Filament,prev,point,.113f*(1-v*.8f),i%2==0?High:Main,power*(1-v));
                    prev=point;
                }
            }
            for(int i=0;i<62;i+=3-detail)
            {
                float v=(t*2+R(i))%1;
                Vector3 d=Side(f,2.4f*i-v*1.46f);
                Vector3 pt=p+d*(.24f+v*.69f)-f*(v*2.13f*Out(u*6));
                if(i<32)Card(Mist,pt,.53f+v*.72f,Main,Sin(v*PI)*power*.84f);
                Speck(pt,f,.041f,.19f,High,Sin(v*PI)*power);
            }
            if(dt>0) Line(Wake,p-f*Min(2.34f,u*dest.magnitude),p,1.29f,Main,power);
            Pulse(dest,f,q,1.08f,0);
            if(q>=0)
            {
                float curse=Out(q/.29f)*(1-S((q-.69f)/.49f));
                Disc(Focus,dest,f,.17f*q,1.85f*curse,White,curse);
                Disc(Ring,dest,Y,0,2.02f*curse,Main,.65f*curse);
                for(int i=0;i<18;i++)
                {
                    float h=(R(i)+q)%1;
                    var d=Side(f,i*2.4f+h);
                    Card(Mist,dest+d*.52f+Y*h*.68f,.78f,Main,curse*Sin(PI*h)*.47f);
                }
            }
        }
    }
}
