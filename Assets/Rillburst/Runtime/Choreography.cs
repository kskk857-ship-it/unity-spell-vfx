using UnityEngine;
using static UnityEngine.Mathf;

namespace Rillburst
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Whorl","Halo","Foam","Wake","Filament","Ring","Core","Fleck"};
        public static readonly int[] Capacity={4,40,96,128,224,40,10,320};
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

        public const int Shots=14;
        public const float Duration=2.50f, Launch=.345f, Flight=.28f, Interval=.09f;
        static readonly Color Ice=new Color(.77f,.98f,1), Sea=new Color(.04f,.68f,1),
            Deep=new Color(.08f,.33f,1), Mint=new Color(.19f,1,.96f);
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            int step=3-detail;
            float last=Launch+Interval*(Shots-1);
            float life=Out(t/.32f)*(1-S((t-last)/.23f));
            Vector3 f=Unit(aim);
            float pulse=t<Launch?0:1-(t-Launch)%Interval/Interval;
            Vector3 mouth=-f*.08f;
            Disc(Focus,mouth,f,6*t,1.31f*life,White,.88f*life);
            Disc(Focus,mouth-f*.17f,f,3*t,.87f*life,Mint,.51f*life);
            Card(Halo,mouth,1.67f,Sea,(.41f+.19f*pulse)*life);
            if(life>.01f)
            {
                float size=(.303f+.071f*(1-pulse))*life;
                Put(Core,mouth,f,Up(f),size,size*1.19f,White,life);
                for(int i=0;i<56;i+=step)
                {
                    int n=95+i*11;
                    float u=(R(n)+t*(1.63f+.94f*R(n+1)))%1;
                    Vector3 d=Side(f,i*2.4f+u*2.71f);
                    Vector3 p=d*(.18f+.57f*(1-u))-f*.42f*(1-u);
                    float k=Sin(u*PI)*life;
                    Speck(p,f-d,.024f+.034f*R(n+2),.061f+.055f*R(n+3),i%3==0?Ice:Sea,k);
                    if(i<15) Line(Filament,p,p+f*.22f-d*.13f,.051f,Mint,k*.62f);
                }
            }
            for(int i=0;i<Shots;i++)
            {
                float age=t-(Launch+Interval*i);
                float q=age-Flight;
                if(age<0 || q>.667f) continue;
                Vector3 target=goals[i];
                Vector3 axis=Unit(target);
                float u=Clamp01(age/Flight);
                Vector3 side=Side(axis,i*2.4f);
                Vector3 pos=target*u+side*(.48f*u*(1-u));
                Vector3 tangent=Unit(target+side*(.48f-.96f*u));
                float power=1-S(q/.022f);
                if(age<.193f)
                {
                    float a=age/.193f;
                    Disc(Ring,axis*(.13f+.49f*a),axis,i,.27f+.69f*Out(a),Ice,.82f*(1-S(a)));
                    Card(Halo,axis*.17f,.78f,Ice,1-S(a*2));
                }
                if(q<.021f)
                {
                    float w=.219f*(1+.11f*R(i+39));
                    Put(Core,pos,tangent,Up(tangent),w,.59f,White,power);
                    Card(Halo,pos,.91f,Sea,.39f*power);
                    Vector3 head=pos+tangent*.06f;
                    float k=Out(age/.066f);
                    Line(Wake,head-tangent*(1.58f*k),head,.39f,White,power);
                    for(int j=0;j<5;j++)
                    {
                        Vector3 d=Side(tangent,j*2.4f+i*.78f);
                        float length=(.87f+1.44f*R(j+i*17))*k;
                        Line(Filament,head+d*.13f-tangent*length,head+d*.075f,.052f,
                            j%2==0?Mint:Ice,.68f*power);
                    }
                    Disc(Ring,pos-tangent*.29f,tangent,i,.32f,Sea,.62f*power);
                    for(int j=0;j<13;j+=step)
                    {
                        float trail=(R(j+i*17)+t*7)%1;
                        Vector3 p=pos-tangent*(.21f+1.49f*trail)+Side(tangent,j*2.4f)*(.06f+trail*.13f);
                        Speck(p,tangent,.03f,.095f,Ice,Sin(PI*trail)*power*k);
                    }
                }
                if(q<0)continue;
                float blast=Out(q/.25f);
                Card(Halo,target,1.96f,Sea,.69f*(1-S(q/.25f)));
                Card(Halo,target,.81f,Ice,1-S(q/.13f));
                Disc(Ring,target-axis*(.043f+q*.18f),axis,i,.26f+1.25f*blast,Sea,.86f*(1-S(q/.23f)));
                for(int j=0;j<36;j+=step)
                {
                    int n=9537+i*647+j*11;
                    float a=q-.029f*R(n),span=.18f+.445f*R(n+1);
                    if(a<=0 || a>=span) continue;
                    Vector3 d=Side(axis,j*2.4f+i);
                    Vector3 v=d*(1.61f+3.51f*R(n+2))-axis*(.31f+3.28f*R(n+3))+Y*1.03f;
                    Vector3 p=target+v*a-Y*(7.4f*a*a);
                    float fade=1-S(a/span);
                    if(j<7)
                    {
                        Line(Wake,target,target+v*.208f*blast,.175f+.131f*R(n+4),j%2==0?Sea:Ice,1-S(q/.185f));
                        Card(Mist,target+d*.43f*blast-axis*.48f*blast,.38f+.47f*blast,White,.16f*fade);
                    }
                    if(j<11) Line(Filament,target,p,.081f,Mint,1-S(q/.16f));
                    Speck(p,v-Y*(14.8f*a),.038f+.06f*R(n+6),.041f+.137f*fade,j%2==0?Ice:Sea,fade);
                }
            }
        }
    }
}
