using UnityEngine;
using static UnityEngine.Mathf;

namespace DualitySeal
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck","Accent","Crest","Shard"};
        public static readonly int[] Capacity={6,54,96,4,196,10,4,410,4,4,4};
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
        public const float Launch=2.74f, Flight=0.69f, Interval=0f, Duration=5f;
        static readonly Color Main=new Color(.99f,.66f,.26f), High=new Color(.88f,.96f,1),Cold=new Color(.27f,.63f,1);
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];float q=t-3.43f;
            float a=Life(t,.6f,3.42f,1.23f);
            float spin=2.31f*t+.73f*t*t;
            float form=Life(t-1.39f,.55f,2.03f,.36f);
            float lift=4.14f*Out((t-1.75f)/.84f)*(1-S((t-2.69f)/.76f));
            var b=p+Y*(.09f+.96f*S((t-2.72f)/.72f));
            var top=b+Y*lift;
            Seal(p,t,4.12f,a,-1);
            Scatter(p,t,3.62f,3.88f,a,216,3.5f);
            for(int j=0;j<2;j++){
                float v=spin+PI*j;var d=D(v);
                float fish=Life(t,.54f,1.46f,.43f);
                var pos=p+d*(2.06f-form*1.31f)+Y*(.54f+.29f*Sin(2*v));
                Part(j==0?Core:Accent,pos,D(v+1.57f),Y,1.33f*fish,fish);
                var prev=pos;
                for(int i=1;i<=48;i++){
                    float u=i/48f;
                    var next=p+D(v-2.38f*u)*(2.06f-.71f*form)+Y*.39f;
                    Line(Filament,prev,next,.54f*(1-u),j==0?Cold:High,fish*(1-u));
                    prev=next;
                }
                Card(Halo,pos,2.4f,j==0?Cold:High,fish);
                Part(j==0?Crest:Shard,b,Y,d,2.09f*form,1,form);
                if(lift>.05f)Part(j==0?Crest:Shard,top,Y,D(-v),2.04f*form,1,form*.9f*S(lift/1.61f));
            }
            Disc(Focus,top,Y,-spin*.36f,8*form,White,form*S(lift/1.61f));
            for(int i=0;i<8;i++){
                float v=i*PI*.25f+t*.34f;
                var d=D(v);float k=Life(t-.47f-i*.15f,.24f,2.94f-i*.15f,.32f);
                var bottom=b+d*3.34f;
                Line(Filament,bottom,bottom+Y*lift,.12f,Main,k*.87f);
                Card(Halo,bottom,1.69f,High,k);
                for(int j=0;j<3;j++){
                    var r=Vector3.Cross(Y,d);
                    var h=bottom+Y*(lift*.51f+j*.19f);
                    if(((i>>j)&1)==0)Line(Filament,h-r*.51f,h+r*.51f,.31f,Main,k);
                    else for(int m=-1;m<=1;m+=2)Line(Filament,h+r*(.075f*m),h+r*(.51f*m),.31f,High,k);
                }
            }
            Pulse(b,Y,q,2.4f,21);Wave(p,q,5.62f);
            if(q>0)for(int i=0;i<3;i++)Disc(Ring,b,Y,0,15*Out(q/(.66f+.21f*i)),High,1-S(q/.97f));
        }
    }
}
