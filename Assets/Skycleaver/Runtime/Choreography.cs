using UnityEngine;
using static UnityEngine.Mathf;

namespace Skycleaver
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck","Accent","Crest","Shard"};
        public static readonly int[] Capacity={4,8,98,124,859,8,4,300,4,4,219};
        const int Focus=0,Halo=1,Mist=2,Wake=3,Filament=4,Ring=5,Core=6,Fleck=7,Accent=8,Crest=9,Shard=10;
        static readonly Vector3 O=Vector3.zero,Y=Vector3.up,Z=Vector3.forward;
        static readonly Color White=Color.white;
        public int detail=2;
        public float brightness=1;
        public Vector3 aim=O;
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
        const float Tau=6.2831853f;
        static readonly Vector3 X=Vector3.right;
        static Vector3 D(float a){return X*Cos(a)+Z*Sin(a);}
        static float Life(float t,float rise,float end,float tail){return Out(t/rise)*(1-S((t-end)/tail));}
        void Seal(Vector3 p,float t,float radius,float life,float spin=1)
        {
            float r=Out(t/.66f)*radius;
            Disc(Focus,p+Y*.034f,Y,t*.36f*spin,r*2,White,life*.78f);
            Disc(Ring,p+Y*.042f,Y,0,r*2.3f,High,life*.5f);
            Card(Halo,p,r*2,Main,.48f*life);
            for(int j=0;j<12;j++){
                float a=Tau*j/12-t*.71f;
                var b=p+D(a)*r*.96f+Y*.07f;
                Line(Filament,b,b+D(a)*.16f,.083f,High,life);
                if(j%3==0)Card(Halo,b,.65f,Main,life);
            }
        }
        void Scatter(Vector3 p,float t,float radius,float height,float strength,int amount, float swirl)
        {
            for(int i=0;i<amount;i+=3-detail)
            {
                int id=350+i*13;
                float u=(R(id)+t*(.27f+R(id+4)*.46f))%1, a=i*2.4f+swirl*u;
                float r=(.3f+.7f*R(id+1))*radius;
                Vector3 d=D(a),b=p+d*r+Y*(height*u);
                var v=Y*height+D(a+PI*.5f)*(swirl*r);
                float s=Sin(PI*u)*strength;
                Speck(b,v,.023f+R(id+2)*.061f,.045f+.17f*R(id+3),i%3==0?High:Main,s);
                if(i%11==0)Card(Halo,b,.33f,Main,s*.69f);
            }
        }
        void Wave(Vector3 p,float q,float r)
        {
            if(q<=0||q>=1.17f)return;
            float a=1-S(q/1.17f);
            Disc(Ring,p+Y*.096f,Y,0,r*2.4f*Out(q/.79f),High,a);
            Disc(Ring,p+Y*.106f,Y,0,r*2.22f*Out(q/1.1f),Main,a);
            for(int j=0;j<61;j+=3-detail){
                var d=D(2.4f*j);
                var pos=p+Y*(.14f+q*R(j)*.69f)+d*(r*(.46f+.54f*R(j+3))*Out(q/.83f));
                Card(Mist,pos,.31f+q*1.83f,Main,a*.44f);
                Speck(pos,d,.062f,.17f+.7f*a,High,a);
            }
        }
        void Part(int id, Vector3 p, Vector3 f, Vector3 up, float w,float h,float a=1){
            if(w>.001f && h>.001f && a>.002f)
                Put(id,p,f,up,w,h,White,a);
        }
        void Flood(Vector3 p,float q,float r){
            if(q<=0||q>2.15f)return;
            Wave(p,q,r);
            for(int j=0;j<152;j+=3-detail){
                float m=q-.23f*R(j+19);if(m<0)continue;
                float a=1-S(m/1.88f);
                var d=D(j*2.4f);
                float y=(2.04f+3.12f*R(j+11))*m-3.69f*m*m;
                var b=p+d*(r*(.41f+.59f*R(j+92))*Out(m/1.42f))+Y*Max(.09f,y);
                Card(Mist,b,1.29f+.98f*m,Main,a*.39f);
                if(y>0){
                    Line(Wake,b-d*.66f-Y*.74f,b+d*.42f,.82f,High,a*.53f);
                    Speck(b,d+Y*(2-4*m),.13f,.37f,White,a);
                }
            }
        }
        public const int Shots=1;
        public const float Launch=2.74f, Flight=1.64f, Interval=0f, Duration=6f;
        static readonly Color Main=new Color(1,.486f,.027f), High=new Color(1,.89f,.62f);
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];var c=p+Y*1.96f;
            float a=Life(t,.84f,2.62f,.28f);
            float u=S((t-2.13f)/.58f);
            float slash=S((t-2.59f)/.23f);
            float q=t-4.38f;
            var d=Unit(X+Y*.071f);
            var n=Unit(Y-X*.071f);
            var blade=Unit(-Y*(1-slash)+X*(.51f+slash*.49f)+Y*(slash*.071f));
            var h=c+Y*(.57f+u*.72f-slash*1.29f)-X*(.57f+u*.33f);
            float gain=Life(t,.68f,2.74f,.15f);
            Body(h,blade,-Z,gain,gain);
            Part(Crest,h+blade*(.12f+u*2.29f),blade,-Z,1,1,a*(1-u*.91f));
            Card(Halo,h,1.36f,Main,a);
            Disc(Focus,c+Z*1.6f,Z,.13f*t,5.09f+4.28f*slash,White,.45f*Life(t,.94f,4.25f,.55f));
            for(int i=0;i<245;i+=3-detail){
                float v=(t*(.42f+R(i)*.54f)+R(i+299))%1;
                var b=h+blade*(v*1.68f)+RandomDir(31*i)*((1-v)*3.76f);
                Speck(b,h-b,.053f,.091f+R(i+32)*.22f,i%4==0?High:Main,a*Sin(PI*v));
            }
            float cut=Life(t-2.74f,.102f,1.64f,.58f);
            float open=Life(t-3.24f,1.27f,1.14f,.88f);
            Part(Accent,c-Z*.12f,Z,n,13.7f,1,open);
            for(int i=-1;i<=1;i+=2){
                var center=c+n*i*open*.38f;
                Line(Filament,center-d*13*cut,center+d*13*cut,.093f+.37f*open,White,cut);
                if(open>0){
                    var last=center-d*10;
                    for(int j=1;j<=130;j++){
                        var tip=center+d*((j-65)*.154f)+n*(open*.18f*R(5*j));
                        Line(Filament,last,tip,.23f,High,open);last=tip;
                        var ray=Unit(n*i+d*(R(j+11)*1.6f-.8f));
                        Line(Filament,tip,tip+ray*open*R(13*j+i)*3.21f,.052f,High,open*.76f);
                        if(j%3==0)Line(Wake,tip,tip+ray*open*(.36f+R(j*19+i)*1.69f),1.41f,Main,open*.71f);
                    }
                }
            }
            if(q>0){
                Card(Halo,c,19.74f,High,1-S(q/.39f));
                Pulse(c,Y,q,2.74f,7);Wave(p,q,8.1f);
                for(int i=0;i<187;i+=3-detail){
                    float s=1-S(q/(1.11f+.47f*R(i)));
                    var dir=Unit(RandomDir(i+17)+Y*(i%2==0?1:-1));
                    var pt=c+d*(16*R(i+14)-8)+dir*(7.18f*Out(q/1.52f));
                    Part(Shard,pt,dir,Up(dir),.29f*s,.77f*s);
                    Line(Filament,pt-dir*2.5f*s,pt,.117f,Main,s);
                }
            }
        }
    }
}
