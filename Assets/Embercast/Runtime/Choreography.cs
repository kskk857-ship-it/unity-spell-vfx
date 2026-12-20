using UnityEngine;
using static UnityEngine.Mathf;

namespace Embercast
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Sigil","Halo","Smoke","Wake","Filament","Ring","Core","Fleck"};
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

        public const int Shots=1;
        public const float Duration=2.20f, Launch=.78f, Flight=.49f, Interval=0;
        static readonly Color Heat=new Color(1,.41f,.065f), Gold=new Color(1,.79f,.23f),
            Lava=new Color(1,.145f,.018f);
        static Vector3 At(Vector3 dest,float u)
        {
            u=Clamp01(u);
            float k=u*(.68f+.32f*u);
            return dest*k+Y*(.91f*k*(1-k));
        }
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration)return;
            int step=3-detail;
            Vector3 goal=goals[0],axis=Unit(goal);
            float dt=t-Launch,u=Clamp01(dt/Flight),q=dt-Flight;
            float charge=S((t-.08f)/.64f);
            float shut=1-S((t-.57f)/.32f);
            float appear=Out(t/.34f);
            Vector3 seal=axis*(-.21f);
            Disc(Focus,seal,axis,1.43f*t,1.89f*appear*(.18f+.82f*shut),White,appear*shut);
            Disc(Ring,seal,axis,t,2.22f*Out(t/.41f),Heat,appear*(1-S(t/.54f)));
            Card(Halo,seal,1.86f,Heat,.41f*appear*shut);
            if(dt>=0)
                Disc(Ring,seal+axis*.22f,axis,0,.48f+1.56f*Out(dt/.34f),Gold,.84f*(1-S(dt/.31f)));
            for(int i=0;i<92;i+=step)
            {
                int n=719+i*17;
                float a=(R(n)+t*(1.25f+R(n+2)))%1;
                Vector3 dir=Side(axis,i*2.4f+a*1.29f);
                Vector3 p=seal+dir*(.18f+.76f*(1-a))+axis*(.32f*a+.054f);
                float k=Sin(a*PI)*appear*shut;
                Speck(p,dir,.018f+.024f*R(n+1),.05f+.11f*R(n+3),i%3==0?Heat:Gold,k);
                if(i%4==0) Line(Filament,p+dir*.24f,p,.056f,Heat,k*.68f);
            }

            Vector3 ball=At(goal,u);
            float size=(.067f+.567f*charge)*appear*(1+.026f*Sin(t*29))*(1-S(q/.116f));
            if(size>.004f)
            {
                Put(Core,ball,axis,Up(axis),size,size*(1+.25f*Sin(PI*u)),White,1);
                Card(Halo,ball,size*3.37f,Heat,.78f);
                Card(Halo,ball,size*2.34f,Lava,.6f);
            }
            if(t>.14f && q<.46f)
            {
                for(int i=0;i<62;i+=step)
                {
                    int n=5437+i*13;
                    float a=(t*(2.31f+R(n)*1.14f)+R(n+1))%1;
                    Vector3 dir=Side(axis,i*2.4f+2.8f*t-a);
                    Vector3 p=At(goal,(dt-.105f*a)/Flight)+dir*(size*.41f);
                    Vector3 tail=p+dir*((.17f+.24f*a)*charge)+Y*.15f*a-axis*.39f*a;
                    Line(Wake,tail,p,size*(.24f+.39f*R(n+2)),i%3==0?Gold:Heat,.77f*Sin(a*PI)*charge*(1-S(q/.11f)));
                }
                if(dt>=0)
                {
                    float intensity=1-S(q/.24f);
                    for(int i=0;i<18;i+=step)
                    {
                        Vector3 side=Side(axis,i*2.4f+8*t);
                        float k=.067f+.123f*R(i+968)+.016f*Sin(t*33+i);
                        Vector3 tail=At(goal,(dt-k)/Flight);
                        Line(Wake,tail+side*.29f,ball+side*.12f,.54f+.4f*R(i+729),i%4==0?Gold:Heat,.36f*intensity);
                        Line(Filament,tail+side*.46f,ball+side*.22f,.078f,Heat,.84f*intensity);
                    }
                    for(int i=0;i<99;i+=step)
                    {
                        int n=2213+11*i;
                        float age=(t+R(n)*.39f)%.39f, past=dt-age;
                        if(past<=0 || past>Flight) continue;
                        Vector3 p=At(goal,past/Flight)+Side(axis,i*2.4f)*(.18f+age*1.04f);
                        if(i%4==0)Card(Mist,p+Y*age,.41f+age*1.15f,White,.43f*(1-S(age/.39f)));
                        Speck(p,axis,.03f,.087f+.19f*R(n+1),i%2==0?Heat:Gold,1-S(age/.39f));
                    }
                }
            }
            if(q<0)return;
            float flash=1-Out(q/.45f);
            Card(Halo,goal,3.94f,Heat,flash);
            Card(Halo,goal,1.74f,Gold,1-S(q/.24f));
            Disc(Ring,goal,axis,0,2.86f*Out(q/.39f),Heat,.92f*(1-S(q/.44f)));
            for(int i=0;i<144;i+=step)
            {
                int n=9211+i*19;
                float age=q-R(n)*.057f,life=.28f+.58f*R(n+1);
                if(age<=0 || age>=life)continue;
                Vector3 dir=RandomDir(n+2);
                Vector3 v=dir*(1.27f+3.52f*R(n+4))-axis*.87f+Y*.84f;
                float a=age/life;
                Vector3 p=goal+v*age-Y*4.81f*age*age;
                if(i<32)
                {
                    Vector3 end=goal+(dir-axis*.19f)*(.45f+.71f*R(n+5))*Out(age/.39f);
                    Line(Wake,goal-(end-goal)*.12f,end,.43f+.33f*R(n+7),i%4==0?Gold:Heat,1-S(age/.37f));
                    Card(Mist,goal+dir*.58f*Out(age/.41f)+Y*age,.42f+.71f*a,White,Sin(a*PI)*.6f);
                }
                if(i<56)Line(Filament,goal,p,.1f,Gold,1-S(age/.22f));
                Speck(p,v-Y*9.62f*age,.027f+.042f*R(n+6),.18f*(1-a)+.034f,i%3==0?Gold:Heat,1-S(a));
            }
        }
    }
}
